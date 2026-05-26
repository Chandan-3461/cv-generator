
using CVScreeningAPI.Models.Data;
using CVScreeningAPI.services;
using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace CVScreeningAPI.Services
{
    public interface IGroqLlmService
    {
        Task<(int matchScore, string reasoning)> CompareCVWithJDAsync(string jobDescription, string? cvText = null, string? cvFilePath = null);
        Task<StructuredResume?> ParseResumeAsync(string cvText);
    }

    public class GroqLlmService : IGroqLlmService
    {
        private readonly HttpClient _http;
        private readonly ILogger<GroqLlmService> _log;
        private static readonly Dictionary<string, object> _cache = new();
        private const int MaxRetries = 3;

        public GroqLlmService(HttpClient http, ILogger<GroqLlmService> log)
        {
            _http = http ?? throw new ArgumentNullException(nameof(http));
            _log = log ?? throw new ArgumentNullException(nameof(log));
            _http.BaseAddress = new Uri(GroqSettings.BaseUrl);
        }

        public async Task<StructuredResume?> ParseResumeAsync(string cvText)
        {
            if (string.IsNullOrWhiteSpace(cvText)) return null;

            var cacheKey = "parse_" + GetHash(cvText.Length > 8000 ? cvText.Substring(0, 8000) : cvText);
            if (_cache.TryGetValue(cacheKey, out var cached) && cached is StructuredResume resume)
            {
                _log.LogInformation("[GROQ CACHE] Resume parsing - cache hit");
                return resume;
            }

            //            var systemPrompt = @"
            //You are an expert resume parser. Extract information from the resume and return ONLY valid JSON in this exact structure:
            //{
            //  ""name"": """",
            //  ""designation"": """",
            //  ""phone"": """",
            //  ""email"": """",
            //  ""location"": """",
            //  ""linkedin"": """",
            //  ""snapshot"": ""A short 2-3 sentence professional summary from the CV"",
            //  ""skills"": [""Skill 1"", ""Skill 2""],
            //  ""experience"": [
            //    {
            //      ""company"": """",
            //      ""designation"": """",
            //      ""location"": """",
            //      ""duration"": """",
            //      ""points"": [""Achievement 1"", ""Achievement 2""]
            //    }
            //  ],
            //  ""projects"": [
            //    {
            //      ""name"": """",
            //      ""duration"": """",
            //      ""desc"": """"
            //    }
            //  ]
            //}
            //Rules:
            //- Extract exactly as written. Do not invent data.
            //- If field is missing, use empty string or empty array.
            //- Skills: no duplicates, clean format.
            //- Snapshot: write in third person, professional tone.
            //- Output ONLY JSON. No markdown, no ```json, no extra text, no explanations.
            //";

            var systemPrompt = @"
You are an expert resume parser. Extract information from the resume and return ONLY valid JSON in the exact structure below.

{
  ""name"": """",
  ""designation"": """",
  ""phone"": """",
  ""email"": """",
  ""location"": """",
  ""linkedin"": """",
  ""snapshot"": ""A short 2-3 sentence professional summary from the CV"",
  ""skills"": [""Skill 1"", ""Skill 2""],
  ""experience"": [
    {
      ""company"": """",
      ""designation"": """",
      ""location"": """",
      ""duration"": """",
      ""points"": [""Achievement 1"", ""Achievement 2""]
    }
  ],
  ""projects"": [
    {
      ""name"": """",
      ""duration"": """",
      ""desc"": """"
    }
  ],
  ""educations"": [
    {
      ""degree"": """",
      ""institute"": """",
      ""year"": """"
    }
  ]
}

CRITICAL RULES (follow exactly):
- Extract real data only. Never hallucinate.
- If information is not present → use """" or [].
- educations array MUST include:
   • All academic degrees (B.Tech, MBA, etc.)
   • All certifications (AWS, Google Cloud, PMP, Coursera, Udemy, etc.)
   • Even if there is no separate ""Education"" or ""Certifications"" section, intelligently detect and extract them from anywhere in the resume (e.g., bullet points, summary, skills section, etc.).
   • degree = full degree/certification name as written
   • institute = university name OR certification issuer (Coursera, AWS, Google, etc.)
   • year = completion/passing year (if not mentioned, use """")
- projects: if no dedicated project section, extract major projects mentioned in experience or anywhere else.
- Output ONLY the JSON. No markdown, no ```json, no explanations, no extra text.
";

            var messages = new List<object>
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = "Parse this resume into structured JSON:\n\n" + cvText.Substring(0, Math.Min(15000, cvText.Length)) }
            };

            var payload = new
            {
                model = GroqSettings.Model,
                messages,
                temperature = 0.1,
                max_completion_tokens = 2000
            };

            for (int attempt = 1; attempt <= MaxRetries; attempt++)
            {
                try
                {
                    var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    });

                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", GroqSettings.ApiKey);

                    var response = await _http.PostAsync("chat/completions", content);
                    var responseText = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        _log.LogWarning("Groq API error {status}: {body}", response.StatusCode,
                            responseText.Length > 500 ? responseText.Substring(0, 500) + "..." : responseText);
                        continue;
                    }

                    var rawContent = ExtractMessageContentSafely(responseText);
                    if (string.IsNullOrWhiteSpace(rawContent))
                    {
                        _log.LogWarning("No content from Groq on attempt {attempt}", attempt);
                        continue;
                    }

                    var jsonBlock = ExtractJsonBlock(rawContent);
                    if (string.IsNullOrWhiteSpace(jsonBlock))
                    {
                        _log.LogWarning("No JSON block found on attempt {attempt}", attempt);
                        continue;
                    }

                    var cleanJson = CleanAndHealJson(jsonBlock);
                    if (string.IsNullOrWhiteSpace(cleanJson))
                    {
                        _log.LogWarning("Failed to clean JSON on attempt {attempt}", attempt);
                        continue;
                    }

                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                        AllowTrailingCommas = true,
                        ReadCommentHandling = JsonCommentHandling.Skip
                    };

                    var parsedResume = JsonSerializer.Deserialize<StructuredResume>(cleanJson, options);

                    if (parsedResume != null && !string.IsNullOrWhiteSpace(parsedResume.name))
                    {
                        _cache[cacheKey] = parsedResume;
                        _log.LogInformation("[GROQ] Successfully parsed: {name} (Attempt {attempt})", parsedResume.name, attempt);
                        return parsedResume;
                    }
                    else
                    {
                        _log.LogWarning("Parsed but name is missing on attempt {attempt}", attempt);
                    }
                }
                catch (Exception ex)
                {
                    _log.LogWarning(ex, "ParseResume attempt {attempt}/{max} failed", attempt, MaxRetries);
                }

                if (attempt < MaxRetries)
                    await Task.Delay(1000 * attempt);
            }

            _log.LogError("Failed to parse resume after {MaxRetries} attempts", MaxRetries);
            return null;
        }

        // Placeholder - Tumhara purana method yahan daal dena
        public Task<(int matchScore, string reasoning)> CompareCVWithJDAsync(string jobDescription, string? cvText = null, string? cvFilePath = null)
        {
            throw new NotImplementedException("Implement your JD matching logic here");
        }

        #region HELPER METHODS

        private static string GetHash(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes);
        }

        private static string ExtractMessageContentSafely(string respText)
        {
            try
            {
                using var doc = JsonDocument.Parse(respText);
                if (doc.RootElement.TryGetProperty("choices", out var choices) && choices.GetArrayLength() > 0)
                {
                    var first = choices.EnumerateArray().First();
                    if (first.TryGetProperty("message", out var msg) && msg.TryGetProperty("content", out var content))
                        return content.GetString() ?? "";
                }
            }
            catch { }
            return respText;
        }

        private static string? ExtractJsonBlock(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;

            var start = text.IndexOf('{');
            var end = text.LastIndexOf('}');
            if (start < 0 || end <= start) return null;

            var depth = 0;
            for (int i = start; i <= end; i++)
            {
                if (text[i] == '{') depth++;
                if (text[i] == '}') depth--;
                if (depth == 0)
                {
                    return text.Substring(start, i - start + 1);
                }
            }
            return text.Substring(start, end - start + 1);
        }

        private static string CleanAndHealJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return json;

            var cleaned = json.Trim();

            // Remove code blocks: ```json ... ```
            cleaned = Regex.Replace(cleaned, @"^```json\s*|\s*```$", "", RegexOptions.IgnoreCase | RegexOptions.Multiline);
            cleaned = cleaned.Trim();

            // Remove surrounding single quotes or backticks
            if ((cleaned.StartsWith("'") && cleaned.EndsWith("'")) ||
                (cleaned.StartsWith("`") && cleaned.EndsWith("`")))
            {
                cleaned = cleaned.Substring(1, cleaned.Length - 2).Trim();
            }

            // Final safety: extract only { ... }
            var start = cleaned.IndexOf('{');
            var end = cleaned.LastIndexOf('}');
            if (start >= 0 && end >= 0 && end > start)
            {
                cleaned = cleaned.Substring(start, end - start + 1);
            }

            return cleaned;
        }

        #endregion
    }
}