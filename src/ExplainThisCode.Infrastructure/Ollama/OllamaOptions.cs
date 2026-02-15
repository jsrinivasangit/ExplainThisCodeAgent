namespace ExplainThisCode.Infrastructure.Ollama;

public sealed class OllamaOptions
{
    public string BaseUrl { get; set; } = "https://ollama.com";
    public string Model { get; set; } = "minimax-m2.5:cloud";
    public string ApiKey { get; set; } = "";
    public int TimeoutSeconds { get; set; } = 120;
}
