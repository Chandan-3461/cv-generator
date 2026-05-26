using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using PhoneNumbers;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace CVScreeningAPI.Services
{
    public class DocumentParser : IDocumentParser
    {
        private readonly ILogger<DocumentParser> _logger;

        public DocumentParser(ILogger<DocumentParser> logger)
        {
            _logger = logger;
        }

        public async Task<string> ExtractTextAsync(IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            return extension switch
            {
                ".pdf" => await ExtractTextFromPdfAsync(file),
                ".docx" => await ExtractTextFromDocxAsync(file),
                _ => throw new NotSupportedException($"File type {extension} is not supported. Only PDF and DOCX are supported.")
            };
        }

        private async Task<string> ExtractTextFromPdfAsync(IFormFile file)
        {
            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            memoryStream.Position = 0;

            try
            {
                using var pdfReader = new PdfReader(memoryStream);
                using var pdfDocument = new PdfDocument(pdfReader);

                var text = new StringBuilder();

                for (int i = 1; i <= pdfDocument.GetNumberOfPages(); i++)
                {
                    var page = pdfDocument.GetPage(i);
                    var strategy = new LocationTextExtractionStrategy();
                    var pageText = PdfTextExtractor.GetTextFromPage(page, strategy);

                    // Clean up the extracted text
                    pageText = CleanExtractedText(pageText);
                    text.AppendLine(pageText);
                }

                var extractedText = text.ToString();
                _logger.LogInformation("Extracted {Length} characters from PDF: {FileName}",
                    extractedText.Length, file.FileName);

                return extractedText;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extracting text from PDF: {FileName}", file.FileName);
                throw new Exception($"Failed to parse PDF file: {ex.Message}", ex);
            }
        }

        private string CleanExtractedText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return text;

            // Remove excessive whitespace while preserving meaningful structure
            var lines = text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            var cleanedLines = new List<string>();

            foreach (var line in lines)
            {
                var trimmed = line.Trim();

                // Skip empty lines or lines that are just whitespace
                if (string.IsNullOrWhiteSpace(trimmed))
                    continue;

                // Remove excessive internal spaces
                trimmed = Regex.Replace(trimmed, @"\s{2,}", " ");

                // Remove lines that are just separators or decoration
                if (trimmed.All(c => c == '-' || c == '=' || c == '_' || c == '*') && trimmed.Length > 5)
                    continue;

                // Check if line is meaningful
                if (trimmed.Length > 2 || IsMeaningfulLine(trimmed))
                {
                    cleanedLines.Add(trimmed);
                }
            }

            // Join with single newline for better structure
            return string.Join("\n", cleanedLines);
        }

        private bool IsMeaningfulLine(string line)
        {
            // Lines that are likely meaningful
            return line.Contains("•") ||
                   line.Contains("✓") ||
                   line.Contains("→") ||
                   line.Contains("|") ||
                   line.Any(char.IsLetterOrDigit);
        }

        private async Task<string> ExtractTextFromDocxAsync(IFormFile file)
        {
            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            memoryStream.Position = 0;

            try
            {
                using var wordDocument = WordprocessingDocument.Open(memoryStream, false);
                var body = wordDocument.MainDocumentPart?.Document.Body;

                if (body == null)
                {
                    _logger.LogWarning("No body found in DOCX: {FileName}", file.FileName);
                    return string.Empty;
                }

                var text = new StringBuilder();

                foreach (var paragraph in body.Descendants<Paragraph>())
                {
                    var paragraphText = paragraph.InnerText.Trim();
                    if (!string.IsNullOrWhiteSpace(paragraphText))
                    {
                        text.AppendLine(CleanExtractedText(paragraphText));
                    }
                }

                var extractedText = text.ToString();
                _logger.LogInformation("Extracted {Length} characters from DOCX: {FileName}",
                    extractedText.Length, file.FileName);

                return extractedText;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extracting text from DOCX: {FileName}", file.FileName);
                throw new Exception($"Failed to parse DOCX file: {ex.Message}", ex);
            }
        }

        public async Task<string?> ExtractCandidateNameAsync(string cvText)
        {
            await Task.Yield();

            if (string.IsNullOrWhiteSpace(cvText))
                return "Unknown Candidate";

            var lines = cvText
                .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(l => l.Trim())
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .ToList();

            if (!lines.Any())
                return "Unknown Candidate";

            var first = lines[0];
            if (IsProbablyName(first))
                return CleanName(first);

            foreach (var line in lines.Take(8))
            {
                if (IsProbablyName(line))
                    return CleanName(line);
            }

            return "Unknown Candidate";
        }


        private bool IsProbablyName(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return false;

            var cleaned = line.Trim()
                              .Replace(",", "")
                              .Replace("\t", " ")
                              .Replace("  ", " ");


            if (cleaned.Contains("http") || cleaned.Contains("www")) return false;
            if (Regex.IsMatch(cleaned, @"\d")) return false;


            string[] badWords =
            {
                "summary","technical skills","experience","professional","education",
                "employment","projects","key","objective","profile"
            };
            if (badWords.Any(x => cleaned.Equals(x, StringComparison.OrdinalIgnoreCase)))
                return false;


            string[] jobTitles =
            {
                "software engineer","developer","senior","lead","architect","manager",
                "analyst","intern","consultant","trainee"
            };
            if (jobTitles.Any(x => cleaned.Equals(x, StringComparison.OrdinalIgnoreCase)))
                return false;

            if (Regex.IsMatch(cleaned, @"^[A-Z][a-z]+[A-Z][a-z]+[A-Z][a-z]+$"))
                return true;

            if (Regex.IsMatch(cleaned, @"\b(pune|mumbai|bangalore|bengaluru|chennai|delhi|india|maharashtra)\b",
                RegexOptions.IgnoreCase))
                return false;


            if (Regex.IsMatch(cleaned, @"^[A-Z][A-Z\s\.]{2,}$"))
                return true;


            if (Regex.IsMatch(cleaned, @"^[A-Za-z][A-Za-z]+(\s[A-Za-z][A-Za-z]+){1,3}$"))
                return true;


            if (Regex.IsMatch(cleaned, @"^[A-Za-z][A-Za-z]+\s([A-Za-z]\.?){1,3}$"))
                return true;

            if (Regex.IsMatch(cleaned, @"^[A-Za-z]+(\s[A-Za-z]\.){1,3}(\s[A-Za-z]+)?$"))
                return true;

            return false;
        }

        private string CleanName(string name)
        {

            name = Regex.Replace(name, @"[^A-Za-z\s]", " ");
            name = Regex.Replace(name, @"\s+", " ").Trim();

            if (Regex.IsMatch(name, @"^[A-Z ]+$"))
            {
                return string.Join(" ",
                    name.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                        .Select(w => char.ToUpper(w[0]) + w.Substring(1).ToLower())
                );
            }

            if (Regex.IsMatch(name, @"^([A-Z]\s+)+[A-Z]$"))
            {
                string merged = Regex.Replace(name, @"\s+", "");
                merged = Regex.Replace(merged, @"(?<!^)([A-Z])", " $1");
                return string.Join(" ",
                    merged.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                          .Select(w => char.ToUpper(w[0]) + w.Substring(1).ToLower()));
            }

            name = Regex.Replace(name, @"(?<!^)([A-Z])", " $1");

            return string.Join(" ",
                name.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                    .Select(w => char.ToUpper(w[0]) + w.Substring(1).ToLower())
            );
        }



        public string ExtractJobTitle(string jobDescription)
        {
            if (string.IsNullOrWhiteSpace(jobDescription))
                return string.Empty;

            var start = jobDescription.IndexOf("Job Title:", StringComparison.OrdinalIgnoreCase);
            if (start == -1)
                return jobDescription.Length > 50 ? jobDescription.Substring(0, 50) : jobDescription;

            start += "Job Title:".Length;
            var end = jobDescription.IndexOfAny(new[] { '\r', '\n' }, start);
            if (end == -1)
                end = jobDescription.Length;

            var jobTitle = jobDescription.Substring(start, end - start).Trim();
            return jobTitle.Length > 50 ? jobTitle.Substring(0, 50) : jobTitle;
        }

        public string ExtractEmail(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            text = text.Replace("\u00A0", " ")
                       .Replace("\u200B", " ")
                       .Replace("\u200C", " ")
                       .Replace("\u200D", " ")
                       .Replace("\t", " ");

            var matches = Regex.Matches(text,
                @"(?i)([a-z0-9._%+-]+@[a-z0-9.-]+\.[a-z]{2,})",
                RegexOptions.IgnoreCase);

            if (matches.Count == 0)
                return string.Empty;

            var email = matches[0].Value.Trim();

            return email.TrimEnd('.', ',', ';', ')', ']', '>', ':');
        }

        public string ExtractMobile(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;


            text = Regex.Replace(text, @"(https?:\/\/\S+|www\.\S+)", " ");
            text = Regex.Replace(text, @"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}", " ");

            var phoneUtil = PhoneNumberUtil.GetInstance();


            string defaultRegion = "IN";


            var matches = phoneUtil.FindNumbers(
                text,
                defaultRegion,
                PhoneNumberUtil.Leniency.POSSIBLE,
                long.MaxValue
            );

            foreach (var match in matches)
            {
                try
                {
                    var phone = match.Number;
                    if (!phoneUtil.IsValidNumber(phone))
                        continue;


                    return phoneUtil.Format(phone, PhoneNumberFormat.INTERNATIONAL);
                }
                catch { }
            }

            return string.Empty;
        }

    }
}