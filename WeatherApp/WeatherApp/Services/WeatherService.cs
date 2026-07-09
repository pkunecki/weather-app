using System.Text.Json;
using WeatherApp.Models;

namespace WeatherApp.Services;

public class WeatherService
{
    private readonly HttpClient _httpClient;

    // The URL template - {0} and {1} are placeholders for latitude and longitude
    // string.Format will replace them with actual values later
    private const string ApiUrlTemplate =
        "https://api.open-meteo.com/v1/forecast?latitude={0}&longitude={1}&current_weather=true";

    // Constructor - HttpClient is injected from outside
    // This makes the class testable: in tests we can pass a fake HttpClient
    public WeatherService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // Fetches raw weather data from the API and returns a WeatherResponse object
    // Returns null if the request fails or the response cannot be parsed
    public async Task<WeatherResponse?> GetWeatherAsync(double latitude, double longitude)
    {
        string url = string.Format(ApiUrlTemplate, latitude, longitude);

        string json = await _httpClient.GetStringAsync(url);

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        return JsonSerializer.Deserialize<WeatherResponse>(json, options);
    }

    // Analyzes the temperature value and returns a human-readable category
    // This is a pure method: no HTTP calls, no side effects - easy to test
    public string GetTemperatureCategory(double temperature)
    {
        if (temperature > 25) return "Hot";
        if (temperature > 15) return "Warm";
        if (temperature > 0) return "Cool";
        return "Freezing";
    }

    // Returns true if the temperature is above zero, false otherwise
    // Another pure method - perfect candidate for unit tests
    public bool IsAboveZero(double temperature)
    {
        return temperature > 0;
    }
}