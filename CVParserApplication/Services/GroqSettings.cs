namespace CVScreeningAPI.services
{
    public static class GroqSettings
    {
        public static string ApiKey =>
            Environment.GetEnvironmentVariable("GROQ_API_KEY");

        // Fast free-tier model
        public const string Model = "llama-3.3-70b-versatile";

        // Groq OpenAI-compatible endpoint
        public const string BaseUrl = "https://api.groq.com/openai/v1/";
    }
}
