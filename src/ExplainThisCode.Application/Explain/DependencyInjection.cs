using Microsoft.Extensions.DependencyInjection;

namespace ExplainThisCode.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<Explain.ExplainCodeUseCase>();
        return services;
    }
}
