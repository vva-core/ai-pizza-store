using PizzaStore.Contracts.Health;

namespace PizzaStore.Core.Health;

internal sealed class HealthService : IHealthService
{
    public HealthResponse GetHealth() => new("ok");
}
