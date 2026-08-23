using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using SchedulingEngine.Contracts;
using Xunit;

namespace MeetingFlow.ComponentTests;

public sealed class SchedulingEngineCapacityTests
    : IClassFixture<WebApplicationFactory<SchedulingEngineEntryPoint>>
{
    private readonly HttpClient _client;

    public SchedulingEngineCapacityTests(
        WebApplicationFactory<SchedulingEngineEntryPoint> factory)
    {
        _client = factory.CreateClient();
    }

    [Theory]
    [InlineData(100, 99, true, 1)]
    [InlineData(100, 100, false, 0)]
    public async Task CheckCapacity_returns_the_expected_result(
        int capacity,
        int registrations,
        bool hasCapacity,
        int availablePlaces)
    {
        var request = new CheckCapacityRequest(capacity, registrations);

        var response = await _client.PostAsJsonAsync(
            "/scheduling/check-capacity",
            request);

        response.EnsureSuccessStatusCode();
        var result = await response.Content
            .ReadFromJsonAsync<CheckCapacityResult>();

        Assert.NotNull(result);
        Assert.Equal(hasCapacity, result.HasCapacity);
        Assert.Equal(availablePlaces, result.AvailablePlaces);
    }

    [Fact]
    public async Task CheckCapacity_rejects_negative_values()
    {
        var request = new CheckCapacityRequest(-1, 0);

        var response = await _client.PostAsJsonAsync(
            "/scheduling/check-capacity",
            request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
