using AzureAirspace.Application.Airport.GetAirportInfo;
using Microsoft.Extensions.DependencyInjection;

namespace AzureAirspace.Application;

/// <summary>
/// Registers the Application layer's services.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);

        services.AddScoped<GetAirportInfoHandler>();

        return services;
    }
}