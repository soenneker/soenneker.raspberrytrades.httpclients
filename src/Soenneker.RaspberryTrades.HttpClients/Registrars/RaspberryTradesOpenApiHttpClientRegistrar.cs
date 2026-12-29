using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.RaspberryTrades.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Registrar;

namespace Soenneker.RaspberryTrades.HttpClients.Registrars;

/// <summary>
/// Registers the OpenAPI HttpClient wrapper for dependency injection.
/// </summary>
public static class RaspberryTradesOpenApiHttpClientRegistrar
{
    /// <summary>
    /// Adds <see cref="RaspberryTradesOpenApiHttpClient"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddRaspberryTradesOpenApiHttpClientAsSingleton(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddSingleton<IRaspberryTradesOpenApiHttpClient, RaspberryTradesOpenApiHttpClient>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="RaspberryTradesOpenApiHttpClient"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddRaspberryTradesOpenApiHttpClientAsScoped(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddScoped<IRaspberryTradesOpenApiHttpClient, RaspberryTradesOpenApiHttpClient>();

        return services;
    }
}
