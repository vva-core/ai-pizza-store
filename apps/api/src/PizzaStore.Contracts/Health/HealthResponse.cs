using System.ComponentModel;

namespace PizzaStore.Contracts.Health;

public sealed record HealthResponse(
    [property: Description("Overall API status, \"ok\" when healthy")] string Status);
