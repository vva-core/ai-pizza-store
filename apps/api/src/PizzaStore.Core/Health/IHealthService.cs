using PizzaStore.Contracts.Health;

namespace PizzaStore.Core.Health;

public interface IHealthService
{
    HealthResponse GetHealth();
}
