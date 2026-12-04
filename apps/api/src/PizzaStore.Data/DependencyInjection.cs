using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace PizzaStore.Data;

public static class DependencyInjection
{
    /// <summary>Registers data access. Empty until the database step adds the DbContext.</summary>
    public static IServiceCollection AddData(this IServiceCollection services, IConfiguration configuration)
    {
        return services;
    }
}
