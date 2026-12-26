namespace SmartSlot.BusinessTier.Configuration
{
    public class LlmOptions
    {
        public const string SectionName = "Llm";

        public bool Enabled { get; set; } = true;
        public string BaseUrl { get; set; } = "https://api.groq.com/openai/v1";
        public string ApiKey { get; set; } = string.Empty;
        public string Model { get; set; } = "openai/gpt-oss-120b";
        public int TimeoutSeconds { get; set; } = 30;
        public decimal Temperature { get; set; } = 0.2m;
    }
}
