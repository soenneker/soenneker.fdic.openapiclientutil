using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.Fdic.HttpClients.Registrars;
using Soenneker.Fdic.OpenApiClientUtil.Abstract;

namespace Soenneker.Fdic.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class FdicOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="FdicOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddFdicOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddFdicOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IFdicOpenApiClientUtil, FdicOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="FdicOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddFdicOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddFdicOpenApiHttpClientAsSingleton()
                .TryAddScoped<IFdicOpenApiClientUtil, FdicOpenApiClientUtil>();

        return services;
    }
}
