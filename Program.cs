using Microsoft.Extensions.Http.Resilience;
using Polly;
using WetherApi.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "WetherApi",
        Version = "v1",
        Description = "API погоды и геокодирования городов"
    });
});
builder.Services.AddControllers();

builder.Services.AddHttpClient<IOpenMeteoClient, OpenMeteoClient>(client =>
    {
        client.BaseAddress = new Uri("https://api.open-meteo.com/");
        client.DefaultRequestHeaders.Add("Accept", "application/json");
    })
    .AddResilienceHandler("open-meteo-pipeline", pipeline =>
    {
        pipeline.AddTimeout(TimeSpan.FromSeconds(10));
        pipeline.AddRetry(new HttpRetryStrategyOptions
        {
            MaxRetryAttempts = 3,
            Delay = TimeSpan.FromMilliseconds(500),
            BackoffType = DelayBackoffType.Exponential,
            UseJitter = true,
            OnRetry = args =>
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"[Polly Retry] Try# {args.AttemptNumber + 1}. " +
                                  $"Message: {args.Outcome.Exception?.Message ?? args.Outcome.Result?.StatusCode.ToString()}");
                Console.ResetColor();
                return ValueTask.CompletedTask;
            }
        });
        pipeline.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
        {
            SamplingDuration = TimeSpan.FromSeconds(30),
            FailureRatio = 0.5,
            MinimumThroughput = 5,
            BreakDuration = TimeSpan.FromSeconds(15),
            OnOpened = _ =>
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Polly Circuit Breaker] Security is work");
                Console.ResetColor();
                return ValueTask.CompletedTask;
            }
        });
        pipeline.AddTimeout(TimeSpan.FromSeconds(3));
    });

builder.Services.AddHttpClient<IGeocodingClient, GeocodingClient>(client =>
{
    client.BaseAddress = new Uri("https://geocoding-api.open-meteo.com/");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "WetherApi v1");
    });
}

app.UseHttpsRedirection();
app.MapControllers();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
    {
        var forecast = Enumerable.Range(1, 5).Select(index =>
                new WeatherForecast
                (
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    Random.Shared.Next(-20, 55),
                    summaries[Random.Shared.Next(summaries.Length)]
                ))
            .ToArray();
        return forecast;
    })
    .WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}