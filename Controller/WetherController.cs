using Microsoft.AspNetCore.Mvc;
using Polly.CircuitBreaker;
using WetherApi.Service;

namespace WeatherApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherController : Controller
    {
        private readonly IOpenMeteoClient _openMeteoClient;
        private readonly IGeocodingClient _geocodingClient;

        public WeatherController(
            IOpenMeteoClient openMeteoClient,
            IGeocodingClient geocodingClient)
        {
            _openMeteoClient = openMeteoClient;
            _geocodingClient = geocodingClient;
        }

        [HttpGet]
        public async Task<IActionResult> GetWeather(
            [FromQuery] string? city,
            CancellationToken cancellationToken = default
        )
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                return BadRequest(new { Error = "Параметр city является обязательным" });
            }

            try
            {
                var location = await _geocodingClient.GetCityCoordinatesAsync(city.Trim(), cancellationToken);
                if (location is null)
                {
                    return NotFound(new { Error = $"Город '{city}' не найден" });
                }

                var data = await _openMeteoClient.GetCurrentWeatherAsync(
                    location.Latitude,
                    location.Longitude,
                    cancellationToken);
                if(data is null)
                {
                    return NotFound("Error, no data from API");
                }
                return Ok(new
                {
                    Source = "Open-Meteo Real Api",
                    City = location.Name,
                    Country = location.Country,
                    Region = location.Region,
                    Coordinates = new { data.Latitude, data.Longitude },
                    data.Timezone,
                    TemperatureCelsius = data.CurrenWeather.Temperature,
                    WindSpeedKmh = data.CurrenWeather.WindSpeed,
                    MeasuredAt = data.CurrenWeather.Time
                });
            }
            catch (BrokenCircuitException)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                {
                    Error = "Circuit Breacker is open: weather service didn`t work"
                });
            }
            catch(HttpRequestException ex)
            {
                return StatusCode(StatusCodes.Status502BadGateway, new
                {
                    Error = "No conect to Open-Meteo",
                    Details = ex.Message
                });
            }
        }
    }
}