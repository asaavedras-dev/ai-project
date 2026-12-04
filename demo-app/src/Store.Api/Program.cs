var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Output caching: responses are cached in memory on the server.
// Durations are configurable via the "OutputCache" section in appsettings.
var cacheSettings = builder.Configuration.GetSection("OutputCache");
var defaultExpiration = TimeSpan.FromSeconds(cacheSettings.GetValue("DefaultExpirationSeconds", 30));
var weatherExpiration = TimeSpan.FromSeconds(cacheSettings.GetValue("WeatherExpirationSeconds", 60));

builder.Services.AddOutputCache(options =>
{
    options.DefaultExpirationTimeSpan = defaultExpiration;
    options.AddPolicy(CachePolicies.Weather, policy => policy
        .Expire(weatherExpiration)
        .Tag(CachePolicies.WeatherTag));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseOutputCache();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast")
.CacheOutput(CachePolicies.Weather);

// Evicts every cached weather forecast response. The endpoint has no auth,
// so it is only exposed in Development.
if (app.Environment.IsDevelopment())
{
    app.MapDelete("/weatherforecast/cache", async (Microsoft.AspNetCore.OutputCaching.IOutputCacheStore store, CancellationToken ct) =>
    {
        await store.EvictByTagAsync(CachePolicies.WeatherTag, ct);
        return Results.NoContent();
    })
    .WithName("EvictWeatherForecastCache");
}

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

static class CachePolicies
{
    public const string Weather = "Weather";
    public const string WeatherTag = "weather";
}

// Exposed so integration tests can use WebApplicationFactory<Program>.
public partial class Program;
