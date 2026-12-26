using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SmartSlot.BusinessTier.Configuration;
using SmartSlot.BusinessTier.Services.Interface;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace SmartSlot.BusinessTier.AI
{
    public class OpenAiCompatibleLlmClient : ILlmClient
    {
        private readonly HttpClient _httpClient;
        private readonly LlmOptions _options;
        private readonly ILogger<OpenAiCompatibleLlmClient> _logger;

        public OpenAiCompatibleLlmClient(
            HttpClient httpClient,
            IOptions<LlmOptions> options,
            ILogger<OpenAiCompatibleLlmClient> logger)
        {
            _httpClient = httpClient;
            _options = options.Value;
            _logger = logger;
        }

        public bool IsConfigured =>
            _options.Enabled && !string.IsNullOrWhiteSpace(ResolveApiKey());

        public async Task<string> CompleteJsonAsync(
            string systemPrompt,
            string userPrompt,
            CancellationToken cancellationToken = default)
        {
            var apiKey = ResolveApiKey();
            if (!_options.Enabled || string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException("LLM is not configured.");
            }

            var baseUrl = (_options.BaseUrl ?? string.Empty).Trim().TrimEnd('/');
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                throw new InvalidOperationException("LLM BaseUrl is missing.");
            }

            var firstAttempt = await SendAsync(baseUrl, apiKey, systemPrompt, userPrompt, useJsonMode: true, cancellationToken);
            if (firstAttempt.Success)
            {
                return firstAttempt.Content!;
            }

            if (firstAttempt.StatusCode == 400)
            {
                _logger.LogWarning("LLM JSON mode failed with status 400. Retrying without response_format.");
                var retry = await SendAsync(baseUrl, apiKey, systemPrompt, userPrompt, useJsonMode: false, cancellationToken);
                if (retry.Success)
                {
                    return retry.Content!;
                }

                throw new InvalidOperationException($"LLM request failed with status {retry.StatusCode}.");
            }

            throw new InvalidOperationException($"LLM request failed with status {firstAttempt.StatusCode}.");
        }

        private async Task<LlmCallResult> SendAsync(
            string baseUrl,
            string apiKey,
            string systemPrompt,
            string userPrompt,
            bool useJsonMode,
            CancellationToken cancellationToken)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/chat/completions");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

            object payload = useJsonMode
                ? new
                {
                    model = _options.Model,
                    temperature = _options.Temperature,
                    response_format = new { type = "json_object" },
                    messages = new object[]
                    {
                        new { role = "system", content = systemPrompt },
                        new { role = "user", content = userPrompt }
                    }
                }
                : new
                {
                    model = _options.Model,
                    temperature = _options.Temperature,
                    messages = new object[]
                    {
                        new { role = "system", content = systemPrompt },
                        new { role = "user", content = userPrompt }
                    }
                };

            request.Content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json");

            using var response = await _httpClient.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "LLM request failed with status {StatusCode}. Body: {Body}",
                    (int)response.StatusCode,
                    Truncate(body));
                return new LlmCallResult(false, (int)response.StatusCode, null);
            }

            var content = ExtractContent(body);
            if (string.IsNullOrWhiteSpace(content))
            {
                throw new InvalidOperationException("LLM returned an empty explanation.");
            }

            return new LlmCallResult(true, (int)response.StatusCode, content);
        }

        private static string? ExtractContent(string body)
        {
            using var document = JsonDocument.Parse(body);
            var contentElement = document.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content");

            if (contentElement.ValueKind == JsonValueKind.String)
            {
                return contentElement.GetString();
            }

            if (contentElement.ValueKind == JsonValueKind.Array)
            {
                var parts = contentElement.EnumerateArray()
                    .Select(part =>
                    {
                        if (part.ValueKind == JsonValueKind.String)
                        {
                            return part.GetString();
                        }

                        if (part.ValueKind == JsonValueKind.Object &&
                            part.TryGetProperty("text", out var text))
                        {
                            return text.GetString();
                        }

                        return null;
                    })
                    .Where(part => !string.IsNullOrWhiteSpace(part));

                return string.Join(string.Empty, parts);
            }

            return contentElement.GetRawText();
        }

        private string ResolveApiKey()
        {
            if (!string.IsNullOrWhiteSpace(_options.ApiKey))
            {
                return _options.ApiKey.Trim();
            }

            return FirstNonEmpty(
                Environment.GetEnvironmentVariable("LLM_API_KEY"),
                Environment.GetEnvironmentVariable("GROQ_API_KEY"),
                Environment.GetEnvironmentVariable("GEMINI_API_KEY"),
                Environment.GetEnvironmentVariable("OPENAI_API_KEY"));
        }

        private static string FirstNonEmpty(params string?[] values)
        {
            return values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value))?.Trim() ?? string.Empty;
        }

        private static string Truncate(string value)
        {
            return value.Length <= 500 ? value : value[..500];
        }

        private sealed record LlmCallResult(bool Success, int StatusCode, string? Content);
    }
}
