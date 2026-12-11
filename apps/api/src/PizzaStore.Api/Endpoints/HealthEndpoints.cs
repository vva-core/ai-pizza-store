using PizzaStore.Contracts.Health;
using PizzaStore.Core.Health;

namespace PizzaStore.Api.Endpoints;

public static class HealthEndpoints
{
    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/health", (IHealthService health) => Results.Ok(health.GetHealth()))
            .WithName("Health")
            .Produces<HealthResponse>();

        return app;
    }
}
