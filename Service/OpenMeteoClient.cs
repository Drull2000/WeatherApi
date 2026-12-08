using WetherApi.Modles;

namespace WetherApi.Service;

public interface IOpenMeteoClient
{
    Task<OpenMeteoResponse?> GetCurrentWeatherAsync(double lat, double lon, CancellationToken cancellationToken = default);
}

public interface IGeocodingClient
{
    Task<GeocodingResult?> GetCityCoordinatesAsync(string city, CancellationToken cancellationToken = default);
}

public class OpenMeteoClient : IOpenMeteoClient
{
    private readonly HttpClient _httpClient;
    public OpenMeteoClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<OpenMeteoResponse?> GetCurrentWeatherAsync(double lat, double lon, CancellationToken cancellationToken = default)
    {
        var latStr = lat.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var lonStr = lon.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var url = $"v1/forecast?latitude={latStr}&longitude={lonStr}&current_weather=true";
        var responce = await _httpClient.GetAsync(url, cancellationToken);
        responce.EnsureSuccessStatusCode();

        return await responce.Content.ReadFromJsonAsync<OpenMeteoResponse>(cancellationToken: cancellationToken);
    }
}

public class GeocodingClient : IGeocodingClient
{
    private readonly HttpClient _httpClient;

    public GeocodingClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<GeocodingResult?> GetCityCoordinatesAsync(
        string city,
        CancellationToken cancellationToken = default)
    {
        var encodedCity = Uri.EscapeDataString(city);
        var response = await _httpClient.GetAsync(
            $"v1/search?name={encodedCity}&count=1&language=uk&format=json",
            cancellationToken);
        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadFromJsonAsync<GeocodingResponse>(cancellationToken: cancellationToken);
        return data?.Results?.FirstOrDefault();
    }
}
