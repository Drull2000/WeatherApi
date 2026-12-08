using System.Text.Json.Serialization;

namespace WetherApi.Modles;

public record OpenMeteoResponse(

    [property: JsonPropertyName("latitude")] double Latitude,
    [property: JsonPropertyName("longitude")] double Longitude,
    [property: JsonPropertyName("timezone")] string Timezone,
    [property: JsonPropertyName("current_weather")] CurrenWeatherDto CurrenWeather
);

public record CurrenWeatherDto(
    [property: JsonPropertyName("temperature")] double Temperature,
    [property: JsonPropertyName("windspeed")] double WindSpeed,
    [property: JsonPropertyName("winddirection")] double WindDirection,
    [property: JsonPropertyName("time")] string Time
);

public record GeocodingResponse(
    [property: JsonPropertyName("results")] IReadOnlyList<GeocodingResult>? Results
);

public record GeocodingResult(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("latitude")] double Latitude,
    [property: JsonPropertyName("longitude")] double Longitude,
    [property: JsonPropertyName("country")] string? Country,
    [property: JsonPropertyName("admin1")] string? Region
);
