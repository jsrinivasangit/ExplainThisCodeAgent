using System.Net.Mime;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using ExplainThisCode.Application.Abstractions;
using Microsoft.Extensions.Options;

namespace ExplainThisCode.Infrastructure.Ollama;

internal sealed class OllamaChatClient : ILlmChatClient
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _http;
    private readonly OllamaOptions _opt;

    public OllamaChatClient(HttpClient http, IOptions<OllamaOptions> opt)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
        _opt = opt?.Value ?? throw new ArgumentNullException(nameof(opt));
    }

    public async Task<string> ChatAsync(IReadOnlyList<ChatMessage> messages, CancellationToken ct)
    {
        if (messages is null) throw new ArgumentNullException(nameof(messages));
        if (messages.Count == 0) return string.Empty;

        var req = new OllamaChatRequest
        {
            Model = _opt.Model,
            Stream = false,
            Messages = messages
                .Select(m => new OllamaMessage(m.Role, m.Content))
                .ToList()
        };

        using var msg = new HttpRequestMessage(HttpMethod.Post, $"{_opt.BaseUrl}/api/chat")
        {
            Content = new StringContent(
                JsonSerializer.Serialize(req, JsonOpts),
                Encoding.UTF8,
                MediaTypeNames.Application.Json)
        };

        // Add Bearer token authorization
        if (!string.IsNullOrWhiteSpace(_opt.ApiKey))
        {
            msg.Headers.Add("Authorization", $"Bearer {_opt.ApiKey}");
        }

        using var resp = await _http.SendAsync(msg, HttpCompletionOption.ResponseHeadersRead, ct);
        var body = await resp.Content.ReadAsStringAsync(ct);

        if (!resp.IsSuccessStatusCode)
            throw new InvalidOperationException($"Ollama error {(int)resp.StatusCode}: {body}");

        OllamaChatResponse? parsed;
        try
        {
            parsed = JsonSerializer.Deserialize<OllamaChatResponse>(body, JsonOpts);
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException($"Failed to parse Ollama response. Body: {body}", ex);
        }

        return parsed?.Message?.Content ?? string.Empty;
    }

    private sealed class OllamaChatRequest
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = "";

        [JsonPropertyName("messages")]
        public List<OllamaMessage> Messages { get; set; } = new();

        [JsonPropertyName("stream")]
        public bool Stream { get; set; }
    }

    private sealed record OllamaMessage(
        [property: JsonPropertyName("role")] string Role,
        [property: JsonPropertyName("content")] string Content
    );

    private sealed class OllamaChatResponse
    {
        [JsonPropertyName("message")]
        public OllamaMessage? Message { get; set; }

        [JsonPropertyName("done")]
        public bool Done { get; set; }
    }
}
