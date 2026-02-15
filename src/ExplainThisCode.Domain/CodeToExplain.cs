namespace ExplainThisCode.Domain;

public sealed record CodeToExplain(string Value)
{
    public const int MaxLength = 200_000;

    public static CodeToExplain Create(string? code)
    {
        var v = (code ?? "").Trim();
        if (v.Length < 5) throw new DomainException("Code is too short.");
        if (v.Length > MaxLength) throw new DomainException("Code is too large.");
        return new CodeToExplain(v);
    }
}
