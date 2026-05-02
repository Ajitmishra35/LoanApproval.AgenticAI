using System.Text.Json;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using System.Text.Json.Serialization;
using Azure;
using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace LoanApproval.Infrastructure.AI;

public sealed class EnterpriseAiClient : IEnterpriseAiClient
{
    private readonly AzureOpenAiOptions _options;
    private readonly ILogger<EnterpriseAiClient> _logger;
    private readonly HttpClient _httpClient;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };
    private IChatClient? _chatClient;

    public EnterpriseAiClient(IOptions<AzureOpenAiOptions> options, IHttpClientFactory httpClientFactory, ILogger<EnterpriseAiClient> logger)
    {
        _options = options.Value;
        _httpClient = httpClientFactory.CreateClient(nameof(EnterpriseAiClient));
        _logger = logger;
    }

    public async Task<(T? Output, bool UsedAi, string Message)> TryGetJsonAsync<T>(string prompt, CancellationToken cancellationToken = default)
    {
        var client = GetClient();
        if (client is null)
        {
            return (default, false, "AI service unavailable. Rule-based evaluation used.");
        }

        try
        {
            var response = await client.GetResponseAsync<T>(prompt, cancellationToken: cancellationToken);
            return (response.Result, true, "Azure OpenAI evaluation used.");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Microsoft.Extensions.AI call failed. Trying Azure OpenAI REST fallback.");
            return await TryRestJsonAsync<T>(prompt, cancellationToken);
        }
    }

    private async Task<(T? Output, bool UsedAi, string Message)> TryRestJsonAsync<T>(string prompt, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            return (default, false, "AI service unavailable. Rule-based evaluation used.");
        }

        try
        {
            var endpoint = _options.Endpoint.TrimEnd('/');
            var apiVersion = string.IsNullOrWhiteSpace(_options.ApiVersion) ? "2025-04-01-preview" : _options.ApiVersion;
            var uri = $"{endpoint}/openai/deployments/{Uri.EscapeDataString(_options.DeploymentName)}/chat/completions?api-version={Uri.EscapeDataString(apiVersion)}";

            using var request = new HttpRequestMessage(HttpMethod.Post, uri);
            request.Headers.Add("api-key", _options.ApiKey);
            request.Content = JsonContent.Create(new
            {
                messages = new[]
                {
                    new { role = "system", content = "Return valid JSON only. Do not wrap the response in markdown." },
                    new { role = "user", content = prompt }
                }
            });

            using var response = await _httpClient.SendAsync(request, cancellationToken);
            var payload = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Azure OpenAI REST fallback failed with HTTP {StatusCode}: {Response}", (int)response.StatusCode, payload);
                return (default, false, "AI service unavailable. Rule-based evaluation used.");
            }

            using var document = JsonDocument.Parse(payload);
            var content = document.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
            var json = ExtractJson(content ?? "");
            var output = JsonSerializer.Deserialize<T>(json, JsonOptions);
            return output is null
                ? (default, false, "AI service unavailable. Rule-based evaluation used.")
                : (output, true, "Azure OpenAI evaluation used.");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Azure OpenAI REST fallback failed. Falling back to deterministic rules.");
            return (default, false, "AI service unavailable. Rule-based evaluation used.");
        }
    }

    private static string ExtractJson(string content)
    {
        var trimmed = content.Trim();
        var fenced = Regex.Match(trimmed, "^```(?:json)?\\s*(?<json>[\\s\\S]*?)\\s*```$", RegexOptions.IgnoreCase);
        return fenced.Success ? fenced.Groups["json"].Value.Trim() : trimmed;
    }

    private IChatClient? GetClient()
    {
        if (_chatClient is not null) return _chatClient;
        if (string.IsNullOrWhiteSpace(_options.Endpoint) || _options.Endpoint.Contains("YOUR-AZURE", StringComparison.OrdinalIgnoreCase))
            return null;

        try
        {
            var endpoint = new Uri(_options.Endpoint);
            var azureClient = string.IsNullOrWhiteSpace(_options.ApiKey)
                ? new AzureOpenAIClient(endpoint, new DefaultAzureCredential())
                : new AzureOpenAIClient(endpoint, new AzureKeyCredential(_options.ApiKey));

            _chatClient = azureClient.GetChatClient(_options.DeploymentName).AsIChatClient();
            return _chatClient;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not initialize Azure OpenAI client.");
            return null;
        }
    }
}
