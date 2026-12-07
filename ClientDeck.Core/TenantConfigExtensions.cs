using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ClientDeck.Core;

public static class TenantConfigExtensions
{
    public static IServiceCollection AddTenantConfig(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<TenantConfig>(configuration);
        services.AddSingleton<ITenantConfig>(serviceProvider =>
            serviceProvider.GetRequiredService<IOptions<TenantConfig>>().Value);

        return services;
    }
}
