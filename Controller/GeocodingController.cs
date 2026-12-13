using Microsoft.AspNetCore.Mvc;
using WetherApi.Service;

namespace WeatherApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GeocodingController : ControllerBase
{
    private readonly IGeocodingClient _geocodingClient;

    public GeocodingController(IGeocodingClient geocodingClient)
    {
        _geocodingClient = geocodingClient;
    }

    [HttpGet]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> GetCoordinates(
        [FromQuery] string? city,
        CancellationToken cancellationToken)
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

            return Ok(new
            {
                City = location.Name,
                location.Country,
                location.Region,
                location.Latitude,
                location.Longitude
            });
        }
        catch (HttpRequestException)
        {
            return StatusCode(StatusCodes.Status502BadGateway, new
            {
                Error = "Не удалось получить координаты от сервиса геокодирования"
            });
        }
    }
}
