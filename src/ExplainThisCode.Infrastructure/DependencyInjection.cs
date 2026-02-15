using ExplainThisCode.Application.Abstractions;
using ExplainThisCode.Infrastructure.Ollama;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ExplainThisCode.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<OllamaOptions>(config.GetSection("Ollama"));

        services.AddHttpClient<ILlmChatClient, OllamaChatClient>((sp, http) =>
        {
            var opt = sp.GetRequiredService<IOptions<OllamaOptions>>().Value;

            http.Timeout = TimeSpan.FromSeconds(opt.TimeoutSeconds);
        });

        return services;
    }
}
