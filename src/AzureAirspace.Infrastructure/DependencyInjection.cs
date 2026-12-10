using Microsoft.Extensions.DependencyInjection;

namespace AzureAirspace.Infrastructure;

/// <summary>
/// Registers the Infrastructure layer's services.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        return services;
    }
}