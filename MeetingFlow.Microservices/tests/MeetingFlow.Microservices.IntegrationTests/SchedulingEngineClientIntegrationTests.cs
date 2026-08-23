using Microsoft.AspNetCore.Mvc.Testing;
using RegistrationsManager.Clients;
using Xunit;

namespace MeetingFlow.Microservices.IntegrationTests;

public sealed class SchedulingEngineClientIntegrationTests
    : IClassFixture<WebApplicationFactory<SchedulingEngineEntryPoint>>
{
    private readonly WebApplicationFactory<SchedulingEngineEntryPoint> _factory;

    public SchedulingEngineClientIntegrationTests(
        WebApplicationFactory<SchedulingEngineEntryPoint> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Registration_client_is_compatible_with_scheduling_engine()
    {
        var client = new SchedulingEngineClient(_factory.CreateClient());

        var result = await client.CheckCapacityAsync(100, 99);

        Assert.True(result.HasCapacity);
        Assert.Equal(1, result.AvailablePlaces);
    }
}
