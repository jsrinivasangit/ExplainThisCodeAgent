namespace ExplainThisCode.Application.Explain;

public sealed record ExplainCodeRequest(
    string Language,
    string Depth,
    string Code,
    string? Context
);
