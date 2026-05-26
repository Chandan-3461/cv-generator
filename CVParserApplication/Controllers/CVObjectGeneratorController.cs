//using CVScreeningAPI.Services;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.CodeAnalysis.Diagnostics;
//using System.Collections.Concurrent;
//using System.Text.RegularExpressions;

//namespace CVParserApplication.Controllers
//{
//    [ApiController]
//    [Route("api/cv-object")]
//    public class CVObjectGeneratorController : ControllerBase
//    {
//        private readonly IDocumentParser _documentParser;
//        private readonly ILogger<CVObjectGeneratorController> _logger;

//        public CVObjectGeneratorController(
//            IDocumentParser documentParser,
//            ILogger<CVObjectGeneratorController> logger)
//        {
//            _documentParser = documentParser;
//            _logger = logger;
//        }

//        // 👉 Add model inside the same controller (Swagger requirement)
//        public class FileUploadRequest
//        {
//            public IFormFile File { get; set; }
//        }

//        [HttpPost("generate")]
//        [Consumes("multipart/form-data")]
//        public async  #region Groq LLM API Parallel
//        [HttpPost("screen/{score}")]
//        [RequestSizeLimit(104_857_600)]
//        [Consumes("multipart/form-data")]
//        public async Task<ActionResult<CVScreeningResponse>> ScreenCVs(int score,
//            [FromForm] string jobDescription,
//            [FromForm] IFormFileCollection cvFiles)
//        {

//            //var scannedByUserId = int.Parse(User.FindFirst("userId")?.Value);
//            var userIdClaim = User.FindFirst("userId")?.Value;

//            if (!int.TryParse(userIdClaim, out var scannedByUserId))
//            {
//                return Unauthorized(new { error = "Invalid or missing user ID in token." });
//            }

//            var loggedInUser = await _db.Users.FindAsync(scannedByUserId);

//            if (loggedInUser == null)
//                return Unauthorized(new { error = "Invalid user" });

//            int groupAdminId = loggedInUser.ApprovalAdmin;


//            Console.WriteLine("[DEBUG] jobDescription length: " + (jobDescription?.Length ?? 0));
//            Console.WriteLine($"[SCREEN] Request received. CV count: {cvFiles?.Count ?? 0}");

//            if (string.IsNullOrWhiteSpace(jobDescription))
//                return BadRequest(new { error = "Job description is required" });

//            if (cvFiles == null || cvFiles.Count == 0)
//                return BadRequest(new { error = "At least one CV file is required" });

//            var results = new ConcurrentBag<CandidateResult>();
//            var dbRecords = new ConcurrentBag<CvAnalysisResult>();

//            await Parallel.ForEachAsync(
//                cvFiles,
//                new ParallelOptions { MaxDegreeOfParallelism = 4 },
//                async (file, ct) =>
//                {
//                    Console.WriteLine($"[PROCESS] → Starting: {file.FileName}");

//                    try
//                    {
//                        var cvText = await _documentParser.ExtractTextAsync(file);

//                        var candidateName = await _documentParser.ExtractCandidateNameAsync(cvText);
//                        var email = _documentParser.ExtractEmail(cvText);
//                        var mobile = _documentParser.ExtractMobile(cvText);

//                        string cleanedCvText = cvText;

//                        if (!string.IsNullOrWhiteSpace(candidateName))
//                            cleanedCvText = cleanedCvText.Replace(candidateName, "", StringComparison.OrdinalIgnoreCase);

//                        if (!string.IsNullOrWhiteSpace(email))
//                            cleanedCvText = cleanedCvText.Replace(email, "", StringComparison.OrdinalIgnoreCase);

//                        if (!string.IsNullOrWhiteSpace(mobile))
//                            cleanedCvText = cleanedCvText.Replace(mobile, "", StringComparison.OrdinalIgnoreCase);

//                        cleanedCvText = Regex.Replace(
//                            cleanedCvText,
//                            @"(\+?\d{1,3}[\s-]?)?(\(?\d{2,5}\)?[\s-]?)?\d{3,5}[\s-]?\d{3,5}",
//                            "",
//                            RegexOptions.IgnoreCase
//                        );

//                        cleanedCvText = Regex.Replace(cleanedCvText, @"https?:\/\/\S+", " ", RegexOptions.IgnoreCase);


//                        cleanedCvText = Regex.Replace(cleanedCvText, @"\s{2,}", " ").Trim();


//                        var (matchScore, reasoning) =
//                            await _groqService.CompareCVWithJDAsync(jobDescription, cleanedCvText);


//                        bool isSelected = matchScore >= score;
//                        var jobTitle = _documentParser.ExtractJobTitle(jobDescription);

//                        var result = new CandidateResult
//                        {
//                            CandidateName = candidateName ?? file.FileName,
//                            Email = email,
//                            ContactNumber = mobile,
//                            MatchScore = matchScore,
//                            IsSelected = isSelected,
//                            Status = isSelected ? "Selected" : "Rejected",
//                            Reasoning = reasoning,
//                            IsDuplicate = false
//                        };



//                        var dbRecord = new CvAnalysisResult
//                        {
//                            CandidateName = result.CandidateName,
//                            Email = email,
//                            ContactNumber = mobile,
//                            Role = jobTitle,
//                            MatchScore = matchScore,
//                            IsSelected = isSelected,
//                            Status = result.Status,
//                            Reasoning = reasoning,
//                            AnalyzedAt = DateTime.UtcNow,
//                            ScannedByUserId = scannedByUserId,
//                            GroupAdminId = groupAdminId
//                        };



//                        using var db = await _dbFactory.CreateDbContextAsync();

//                        bool isDuplicate = await db.CvAnalysisResults.AnyAsync(r =>
//                            r.CandidateName == dbRecord.CandidateName &&
//                            r.Email == dbRecord.Email &&
//                            r.ContactNumber == dbRecord.ContactNumber &&
//                            r.Role == dbRecord.Role &&
//                            r.MatchScore == dbRecord.MatchScore &&
//                            r.Reasoning == dbRecord.Reasoning
//                        );

//                        result.IsDuplicate = isDuplicate;

//                        if (!isDuplicate)
//                            dbRecords.Add(dbRecord);

//                        results.Add(result);

//                        Console.WriteLine($"[RESULT] {result.CandidateName} → Score: {matchScore}%");
//                    }
//                    catch (Exception ex)
//                    {
//                        Console.WriteLine($"[ERROR] {file.FileName}: {ex.Message}");
//                        results.Add(new CandidateResult
//                        {
//                            CandidateName = file.FileName,
//                            MatchScore = 0,
//                            IsSelected = false,
//                            Status = "Rejected",
//                            Reasoning = $"Error: {ex.Message}",
//                            IsDuplicate = false
//                        });
//                    }
//                });


//            if (dbRecords.Count > 0)
//            {
//                try
//                {
//                    await _db.CvAnalysisResults.AddRangeAsync(dbRecords);
//                    await _db.SaveChangesAsync();
//                    Console.WriteLine($"[DB] Saved {dbRecords.Count} records.");
//                }
//                catch (Exception ex)
//                {
//                    Console.WriteLine($"[DB BULK ERROR] {ex.Message}");
//                }
//            }

//            var response = new CVScreeningResponse
//            {
//                Results = results.ToList(),
//                TotalCandidates = results.Count,
//                SelectedCount = results.Count(r => r.IsSelected),
//                RejectedCount = results.Count(r => !r.IsSelected)
//            };

//            Console.WriteLine($"[DONE] Screening complete. Selected: {response.SelectedCount}/{response.TotalCandidates}");
//            return Ok(response);
//        }
//        #endregion GenerateObject([FromForm] FileUploadRequest request)
//        {
//            if (request.File == null || request.File.Length == 0)
//                return BadRequest("No file uploaded.");

//            var file = request.File;

//            try
//            {
//                string text = await _documentParser.ExtractTextAsync(file);

//                string? name = await _documentParser.ExtractCandidateNameAsync(text);
//                string email = _documentParser.ExtractEmail(text);
//                string mobile = _documentParser.ExtractMobile(text);

//                var result = new
//                {
//                    fileName = file.FileName,
//                    candidateName = name ?? "Unknown Candidate",
//                    email,
//                    mobile,
//                    textLength = text.Length,
//                    extractedText = text.Length > 700
//                        ? text.Substring(0, 700) + "..."
//                        : text
//                };

//                _logger.LogInformation("Generated CV object for {File}", file.FileName);

//                return Ok(result);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Failed generating CV object for file: {File}", file?.FileName);
//                return StatusCode(500, new
//                {
//                    error = "Failed to parse CV",
//                    details = ex.Message
//                });
//            }
//        }
//    }
//}
