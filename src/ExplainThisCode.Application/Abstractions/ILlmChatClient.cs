namespace ExplainThisCode.Application.Abstractions;

public interface ILlmChatClient
{
    Task<string> ChatAsync(IReadOnlyList<ChatMessage> messages, CancellationToken ct);
}

public sealed record ChatMessage(string Role, string Content);
