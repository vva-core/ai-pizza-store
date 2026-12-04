using Microsoft.Extensions.DependencyInjection;
using PizzaStore.Core.Health;

namespace PizzaStore.Core;

public static class DependencyInjection
{
    /// <summary>Registers the services that hold the business rules.</summary>
    public static IServiceCollection AddCore(this IServiceCollection services)
    {
        services.AddSingleton<IHealthService, HealthService>();
        return services;
    }
}
