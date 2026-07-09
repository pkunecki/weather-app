using WeatherApp.Services;

namespace WeatherApp.Tests;

public class WeatherServiceTests
{
    // We create a shared instance of WeatherService for all tests in this class.
    // Note: we pass a plain HttpClient here.
    // The HTTP-calling method (GetWeatherAsync) is NOT tested in unit tests
    // because it requires a real network connection - that's an integration test.
    // We only test the pure methods: IsAboveZero and GetTemperatureCategory.
    private readonly WeatherService _service = new WeatherService(new HttpClient());

    // ==========================================================
    // Tests for IsAboveZero
    // ==========================================================

    [Fact]
    public void IsAboveZero_WhenTemperatureIsPositive_ReturnsTrue()
    {
        // Arrange – prepare the input value
        double temperature = 15.0;

        // Act – call the method we are testing
        bool result = _service.IsAboveZero(temperature);

        // Assert – check that the result matches our expectation
        // Assert.True fails the test if the value is not true
        Assert.True(result);
    }

    [Fact]
    public void IsAboveZero_WhenTemperatureIsNegative_ReturnsFalse()
    {
        // Arrange
        double temperature = -5.0;

        // Act
        bool result = _service.IsAboveZero(temperature);

        // Assert
        // Assert.False fails the test if the value is not false
        Assert.False(result);
    }

    [Fact]
    public void IsAboveZero_WhenTemperatureIsExactlyZero_ReturnsFalse()
    {
        // Arrange
        // Edge case: zero is NOT above zero, so we expect false
        double temperature = 0.0;

        // Act
        bool result = _service.IsAboveZero(temperature);

        // Assert
        Assert.False(result);
    }

    // ==========================================================
    // Tests for GetTemperatureCategory
    // ==========================================================

    [Fact]
    public void GetTemperatureCategory_WhenTemperatureAbove25_ReturnsHot()
    {
        // Arrange
        double temperature = 30.0;

        // Act
        string category = _service.GetTemperatureCategory(temperature);

        // Assert
        // Assert.Equal(expected, actual)
        // First argument = what we expect
        // Second argument = what the method actually returned
        Assert.Equal("Hot", category);
    }

    [Fact]
    public void GetTemperatureCategory_WhenTemperatureIsBetween15And25_ReturnsWarm()
    {
        // Arrange
        double temperature = 20.0;

        // Act
        string category = _service.GetTemperatureCategory(temperature);

        // Assert
        Assert.Equal("Warm", category);
    }

    [Fact]
    public void GetTemperatureCategory_WhenTemperatureIsBetween0And15_ReturnsCool()
    {
        // Arrange
        double temperature = 5.0;

        // Act
        string category = _service.GetTemperatureCategory(temperature);

        // Assert
        Assert.Equal("Cool", category);
    }

    [Fact]
    public void GetTemperatureCategory_WhenTemperatureIsBelowZero_ReturnsFreezing()
    {
        // Arrange
        double temperature = -10.0;

        // Act
        string category = _service.GetTemperatureCategory(temperature);

        // Assert
        Assert.Equal("Freezing", category);
    }

    // ==========================================================
    // The same tests written more concisely using [Theory]
    // ==========================================================

    // [Theory] + [InlineData] runs the same test logic
    // for multiple sets of input data.
    // This avoids writing four nearly identical test methods.
    [Theory]
    [InlineData(30.0, "Hot")]
    [InlineData(20.0, "Warm")]
    [InlineData(5.0, "Cool")]
    [InlineData(-10.0, "Freezing")]
    public void GetTemperatureCategory_ForVariousTemperatures_ReturnsCorrectCategory(
        double temperature,
        string expectedCategory)
    {
        // Arrange - input data comes from [InlineData] attributes above
        // Act
        string result = _service.GetTemperatureCategory(temperature);

        // Assert
        Assert.Equal(expectedCategory, result);
    }
}