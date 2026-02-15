using ExplainThisCode.Application;
using ExplainThisCode.Application.Explain;
using ExplainThisCode.Domain;
using ExplainThisCode.Infrastructure;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(o =>
{
    o.AddPolicy("dev", p => p
        .WithOrigins("http://localhost:5173")
        .AllowAnyHeader()
        .AllowAnyMethod());
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddOpenApi();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseCors("dev");

app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));

app.MapPost("/api/explain", async (ExplainApiRequest req, ExplainCodeUseCase useCase, CancellationToken ct) =>
{
    try
    {
        var result = await useCase.ExecuteAsync(
            new ExplainCodeRequest(req.Language, req.Depth, req.Code, req.Context),
            ct
        );

        return Results.Ok(new { explanationMarkdown = result.ExplanationMarkdown });
    }
    catch (DomainException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.Run();

public sealed class ExplainApiRequest
{
    public string Language { get; set; } = "csharp";
    public string Depth { get; set; } = "medium";
    public string Code { get; set; } = "";
    public string? Context { get; set; }
}
