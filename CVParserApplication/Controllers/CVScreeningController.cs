using CVScreeningAPI.Models.Data;
using CVScreeningAPI.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;

namespace CVScreeningAPI.Controllers
{
    [ApiController]
    [Route("api/cv-screening")]
    public class CVScreeningController : ControllerBase
    {
        private readonly IDocumentParser _documentParser;
        private readonly ILogger<CVScreeningController> _logger;
        private readonly IGroqLlmService _groqService;

        public CVScreeningController(
            IDocumentParser documentParser,
            IGroqLlmService groqService,
            ILogger<CVScreeningController> logger)
        {
            _documentParser = documentParser;
            _groqService = groqService;
            _logger = logger;
        }

        [HttpGet("health")]
        public IActionResult HealthCheck() => Ok(new { status = "healthy", version = "FINAL" });

        public class ParseRequest
        {
            [Required] public List<IFormFile> Files { get; set; } = new();
        }

        public class DebugRequest
        {
            [Required] public IFormFile File { get; set; } = null!;
        }

        [HttpPost("parse")]
        [RequestSizeLimit(104_857_600)]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> ParseCVs([FromForm] ParseRequest request)
        {
            if (request.Files == null || request.Files.Count == 0)
                return BadRequest(new { error = "Upload at least one CV" });

            var results = new ConcurrentBag<object>();

            await Parallel.ForEachAsync(request.Files.Where(f => f.Length > 0),
                new ParallelOptions { MaxDegreeOfParallelism = 8 },
                async (file, ct) =>
                {
                    try
                    {
                        var cvText = await _documentParser.ExtractTextAsync(file);
                        if (string.IsNullOrWhiteSpace(cvText))
                        {
                            results.Add(new { fileName = file.FileName, error = "Empty CV" });
                            return;
                        }

                        var name = (await _documentParser.ExtractCandidateNameAsync(cvText))?.Trim();
                        var email = _documentParser.ExtractEmail(cvText)?.Trim();
                        var phone = _documentParser.ExtractMobile(cvText)?.Trim();

                        var groq = await _groqService.ParseResumeAsync(cvText);

                      var candidate = new
{
    name = !string.IsNullOrWhiteSpace(name) ? name : (groq?.name ?? "Unknown Candidate"),
    designation = groq?.designation ?? "",
    phone = !string.IsNullOrWhiteSpace(phone) ? phone : (groq?.phone ?? ""),
    email = !string.IsNullOrWhiteSpace(email) ? email : (groq?.email ?? ""),
    location = groq?.location ?? "",
    linkedin = groq?.linkedin ?? "",
    snapshot = groq?.snapshot ?? "",
    skills = groq?.skills ?? new List<string>(),
    // Yeh line ab 100% safe hai kyunki ?? operator list ko handle kar lega
    experience = groq?.experience ?? new List<ExperienceEntry>(),
    projects = groq?.projects ?? new List<ProjectEntry>(),
                          educations = groq?.educations ?? new List<EducationAndCertification>()
                      };

                        results.Add(new { fileName = file.FileName, candidate });
                    }
                    catch (Exception ex)
                    {
                        results.Add(new
                        {
                            fileName = file.FileName,
                            candidate = new { name = "Failed", email = "", phone = "" },
                            error = ex.Message
                        });
                    }
                });

            return Ok(new
            {
                total = results.Count,
                results = results.OrderBy(x => (x as dynamic)?.fileName?.ToString() ?? "").ToList()
            });
        }

        [HttpPost("debug/parse-one")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> ParseOne([FromForm] DebugRequest request)
        {
            if (request.File == null) return BadRequest("No file");

            var text = await _documentParser.ExtractTextAsync(request.File);
            var name = await _documentParser.ExtractCandidateNameAsync(text) ?? "";
            var email = _documentParser.ExtractEmail(text) ?? "";
            var phone = _documentParser.ExtractMobile(text) ?? "";
            var groq = await _groqService.ParseResumeAsync(text);

            var candidate = new
            {
                name = !string.IsNullOrWhiteSpace(name) ? name.Trim() : (groq?.name ?? "Unknown"),
                designation = groq?.designation ?? "",
                phone = !string.IsNullOrWhiteSpace(phone) ? phone.Trim() : (groq?.phone ?? ""),
                email = !string.IsNullOrWhiteSpace(email) ? email.Trim() : (groq?.email ?? ""),
                location = groq?.location ?? "",
                linkedin = groq?.linkedin ?? "",
                snapshot = groq?.snapshot ?? "",
                skills = groq?.skills ?? new List<string>(),
                experience = groq?.experience ?? new List<ExperienceEntry>(),
                projects = groq?.projects ?? new List<ProjectEntry>(),
                educations = groq?.educations ?? new List<EducationAndCertification>()
            };

            return Ok(new { fileName = request.File.FileName, candidate });
        }
    }
}