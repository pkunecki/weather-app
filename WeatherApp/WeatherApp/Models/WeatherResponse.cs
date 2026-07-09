using System.Text.Json.Serialization;

namespace WeatherApp.Models;

// Represents the top-level response object from the Open-Meteo API
public class WeatherResponse
{
    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }

    // Nested object - maps to the "current_weather" key in JSON
    [JsonPropertyName("current_weather")]
    public CurrentWeather? CurrentWeather { get; set; }
}

// Represents the "current_weather" nested object
public class CurrentWeather
{
    [JsonPropertyName("temperature")]
    public double Temperature { get; set; }

    [JsonPropertyName("windspeed")]
    public double WindSpeed { get; set; }

    [JsonPropertyName("time")]
    public string? Time { get; set; }
}