using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Store.Api.Tests;

public class WeatherForecastCacheTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public WeatherForecastCacheTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetWeatherForecast_ReturnsCachedResponse_OnSubsequentRequests()
    {
        var client = _factory.CreateClient();
        await client.DeleteAsync("/weatherforecast/cache");

        var first = await client.GetAsync("/weatherforecast");
        var second = await client.GetAsync("/weatherforecast");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        // Forecasts are random, so identical bodies mean the second hit came from cache.
        Assert.Equal(await first.Content.ReadAsStringAsync(), await second.Content.ReadAsStringAsync());
        Assert.NotNull(second.Headers.Age);
    }

    [Fact]
    public async Task EvictCache_ForcesFreshResponse()
    {
        var client = _factory.CreateClient();

        await client.GetAsync("/weatherforecast");
        var cached = await client.GetAsync("/weatherforecast");
        Assert.NotNull(cached.Headers.Age);

        var evict = await client.DeleteAsync("/weatherforecast/cache");
        Assert.Equal(HttpStatusCode.NoContent, evict.StatusCode);

        var fresh = await client.GetAsync("/weatherforecast");
        Assert.Equal(HttpStatusCode.OK, fresh.StatusCode);
        Assert.Null(fresh.Headers.Age);
    }
}
