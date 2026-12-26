namespace SmartSlot.BusinessTier.Services.Interface
{
    public interface ILlmClient
    {
        bool IsConfigured { get; }

        Task<string> CompleteJsonAsync(
            string systemPrompt,
            string userPrompt,
            CancellationToken cancellationToken = default);
    }
}
