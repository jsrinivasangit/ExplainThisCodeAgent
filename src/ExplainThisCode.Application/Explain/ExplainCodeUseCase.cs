using ExplainThisCode.Application.Abstractions;
using ExplainThisCode.Domain;

namespace ExplainThisCode.Application.Explain;

public sealed class ExplainCodeUseCase
{
    private readonly ILlmChatClient _llm;

public ExplainCodeUseCase(ILlmChatClient llm)  
{  
    _llm = llm ?? throw new ArgumentNullException(nameof(llm));  
}  

public async Task<ExplainCodeResult> ExecuteAsync(ExplainCodeRequest request, CancellationToken ct)  
{  
    if (request is null)  
        throw new ArgumentNullException(nameof(request));  

    var code = CodeToExplain.Create(request.Code);  

    var language = string.IsNullOrWhiteSpace(request.Language)  
        ? "csharp"  
        : request.Language.Trim();  

    var depth = NormalizeDepth(request.Depth);  

    var context = string.IsNullOrWhiteSpace(request.Context)  
        ? "N/A"  
        : request.Context.Trim();  

    var messages = new List<ChatMessage>  
    {  
        new ChatMessage("system", BuildSystemPrompt(depth)),
        new ChatMessage("user", BuildUserPrompt(language, context, code.Value))  
    };  

    var response = await _llm.ChatAsync(messages, ct);  

    return new ExplainCodeResult((response ?? string.Empty).Trim());  
}  

private static string NormalizeDepth(string? depth)  
{  
    var value = (depth ?? "medium").Trim().ToLowerInvariant();  

    if (value == "short") return "short";  
    if (value == "deep") return "deep";  

    return "medium";  
}  

private static string BuildSystemPrompt(string depth)  
{  
    var detailInstruction = depth switch  
    {  
        "short" => "Be concise and brief.",  
        "deep" => "Provide detailed explanation including edge cases and improvements.",  
        _ => "Provide balanced explanation with clarity."  
    };  

    return  
        "You explain source code clearly to software developers.\n\n" +  
        "Rules:\n" +  
        "- Do not guess unknown behavior.\n" +  
        "- If something is not visible in the code, say it is unknown.\n" +  
        "- Use Markdown formatting.\n\n" +  
        "Provide sections:\n" +  
        "1) Summary\n" +  
        "2) What it does\n" +  
        "3) How it works\n" +  
        "4) Issues or edge cases\n" +  
        "5) Improvements\n" +  
        "6) Suggested tests\n\n" +  
        "Detail level: " + detailInstruction;  
}  

private static string BuildUserPrompt(string language, string context, string code)  
{  
    var fence = new string('`', 3);  

    return  
        "Language: " + language + "\n" +  
        "Context: " + context + "\n\n" +  
        "Explain the following code:\n\n" +  
        fence + language + "\n" +  
        code + "\n" +  
        fence;  
}  
}