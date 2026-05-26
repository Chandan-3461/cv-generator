namespace CVScreeningAPI.Services
{
    public interface IDocumentParser
    {
        Task<string> ExtractTextAsync(IFormFile file);
        Task<string?> ExtractCandidateNameAsync(string cvText);
        string ExtractJobTitle(string jobDescription);
        string ExtractEmail(string text);
        string ExtractMobile(string text);
    }
}