using WeatherApp.Services;

// Create an HttpClient - our tool for communicating with the internet
using var httpClient = new HttpClient();

// Create the service and inject the HttpClient into it
var weatherService = new WeatherService(httpClient);

Console.WriteLine("Fetching weather data for Warsaw...");

try
{
    // Warsaw coordinates: latitude 52.23, longitude 21.01
    var response = await weatherService.GetWeatherAsync(52.23, 21.01);

    if (response?.CurrentWeather is null)
    {
        Console.WriteLine("Could not retrieve current weather data.");
        return;
    }

    double temperature = response.CurrentWeather.Temperature;
    double windSpeed = response.CurrentWeather.WindSpeed;
    string time = response.CurrentWeather.Time ?? "unknown";

    // Use service methods to analyze the data
    string category = weatherService.GetTemperatureCategory(temperature);
    bool aboveZero = weatherService.IsAboveZero(temperature);

    Console.WriteLine("========================================");
    Console.WriteLine("        CURRENT WEATHER IN WARSAW       ");
    Console.WriteLine("========================================");
    Console.WriteLine($"  Temperature : {temperature} °C ({category})");
    Console.WriteLine($"  Wind speed  : {windSpeed} km/h");
    Console.WriteLine($"  Time        : {time}");
    Console.WriteLine($"  Above zero  : {aboveZero}");
    Console.WriteLine("========================================");
}
catch (HttpRequestException ex)
{
    // Handles network errors (no internet, API unreachable, etc.)
    Console.WriteLine($"Network error: {ex.Message}");
}