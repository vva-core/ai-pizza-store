using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using PizzaStore.Contracts.Health;
using PizzaStore.Core.Health;

namespace PizzaStore.Api.Tests;

public class HealthEndpointTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Get_health_returns_ok_status()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<HealthResponse>();
        Assert.Equal("ok", body?.Status);
    }

    [Fact]
    public void Health_service_is_registered_by_core()
    {
        using var scope = factory.Services.CreateScope();

        var health = scope.ServiceProvider.GetRequiredService<IHealthService>();

        Assert.Equal("ok", health.GetHealth().Status);
    }
}
