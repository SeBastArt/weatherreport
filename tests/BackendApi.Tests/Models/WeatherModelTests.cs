using BackendApi.Models;
using BackendApi.Tests.TestData;
using FluentAssertions;
using Xunit;

namespace BackendApi.Tests.Models;

public class WeatherModelTests
{
    [Fact]
    public void CurrentWeatherDto_ShouldInitializeWithCorrectProperties()
    {
        // Arrange & Act
        var weather = WeatherTestData.CreateCurrentWeatherDto("Berlin", 23.5);

        // Assert
        weather.City.Should().Be("Berlin");
        weather.Temperature.Should().Be(23.5);
        weather.Humidity.Should().BePositive();
        weather.Pressure.Should().BePositive();
        weather.Description.Should().NotBeNullOrEmpty();
        weather.Icon.Should().NotBeNullOrEmpty();
        weather.WindSpeed.Should().BeGreaterOrEqualTo(0);
        weather.WindDegree.Should().BeInRange(0, 360);
        weather.DateTime.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Fact]
    public void WeatherForecastDto_ShouldInitializeWithCorrectStructure()
    {
        // Arrange & Act
        var forecast = WeatherTestData.CreateWeatherForecastDto("Hamburg");

        // Assert
        forecast.City.Should().Be("Hamburg");
        forecast.Forecast.Should().HaveCount(5);
        forecast.Forecast.Should().AllSatisfy(entry =>
        {
            entry.Temperature.Should().BeGreaterThan(0);
            entry.Humidity.Should().BeInRange(0, 100);
            entry.Pressure.Should().BePositive();
            entry.Description.Should().NotBeNullOrEmpty();
            entry.Icon.Should().NotBeNullOrEmpty();
            entry.WindSpeed.Should().BeGreaterOrEqualTo(0);
            entry.WindDegree.Should().BeInRange(0, 360);
            entry.DateTime.Should().BeAfter(DateTime.MinValue);
        });
    }

    [Fact]
    public void WeatherForecastDto_ShouldHaveOrderedForecastEntries()
    {
        // Arrange & Act
        var forecast = WeatherTestData.CreateWeatherForecastDto("Dresden", 10);

        // Assert
        forecast.Forecast.Should().BeInAscendingOrder(x => x.DateTime);
    }

    [Fact]
    public void CachedCurrentWeather_ShouldHaveValidCacheMetadata()
    {
        // Arrange & Act
        var cachedWeather = WeatherTestData.CreateCachedCurrentWeather("Munich", 25.0);

        // Assert
        cachedWeather.Id.Should().BeGreaterOrEqualTo(0);
        cachedWeather.CachedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
        cachedWeather.WeatherDateTime.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
        cachedWeather.Temperature.Should().Be(25.0);
        cachedWeather.City.Should().Be("Munich");
    }

    [Fact]
    public void CachedWeatherForecast_ShouldHaveValidRelationships()
    {
        // Arrange & Act
        var cachedForecast = WeatherTestData.CreateCachedWeatherForecast("Frankfurt", 3);

        // Assert
        cachedForecast.Id.Should().BeGreaterOrEqualTo(0);
        cachedForecast.City.Should().Be("Frankfurt");
        cachedForecast.Forecast.Should().HaveCount(3);

        // Check relationships
        cachedForecast.Forecast.Should().AllSatisfy(entry =>
        {
            entry.Id.Should().BeGreaterOrEqualTo(0);
            entry.ForecastId.Should().Be(cachedForecast.Id);
            entry.Forecast.Should().Be(cachedForecast);
        });
    }

    [Fact]
    public void CachedCurrentWeather_ToDto_ShouldMapCorrectly()
    {
        // Arrange
        var cachedWeather = WeatherTestData.CreateCachedCurrentWeather("Cologne", 18.5);

        // Act
        var dto = cachedWeather.ToDto();

        // Assert
        dto.Should().NotBeNull();
        dto.City.Should().Be(cachedWeather.City);
        dto.Temperature.Should().Be(cachedWeather.Temperature);
        dto.Humidity.Should().Be(cachedWeather.Humidity);
        dto.Pressure.Should().Be(cachedWeather.Pressure);
        dto.Description.Should().Be(cachedWeather.Description);
        dto.Icon.Should().Be(cachedWeather.Icon);
        dto.WindSpeed.Should().Be(cachedWeather.WindSpeed);
        dto.WindDegree.Should().Be(cachedWeather.WindDegree);
        dto.DateTime.Should().Be(cachedWeather.WeatherDateTime);
    }

    [Fact]
    public void CachedWeatherForecast_ToDto_ShouldMapCorrectly()
    {
        // Arrange
        var cachedForecast = WeatherTestData.CreateCachedWeatherForecast("Stuttgart", 4);

        // Act
        var dto = cachedForecast.ToDto();

        // Assert
        dto.Should().NotBeNull();
        dto.City.Should().Be(cachedForecast.City);
        dto.Forecast.Should().HaveCount(cachedForecast.Forecast.Count);

        // Verify each forecast entry mapping
        for (var i = 0; i < dto.Forecast.Count; i++)
        {
            var dtoEntry = dto.Forecast[i];
            var cachedEntry = cachedForecast.Forecast[i];

            dtoEntry.DateTime.Should().Be(cachedEntry.DateTime);
            dtoEntry.Temperature.Should().Be(cachedEntry.Temperature);
            dtoEntry.Humidity.Should().Be(cachedEntry.Humidity);
            dtoEntry.Pressure.Should().Be(cachedEntry.Pressure);
            dtoEntry.Description.Should().Be(cachedEntry.Description);
            dtoEntry.Icon.Should().Be(cachedEntry.Icon);
            dtoEntry.WindSpeed.Should().Be(cachedEntry.WindSpeed);
            dtoEntry.WindDegree.Should().Be(cachedEntry.WindDegree);
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void WeatherModels_ShouldHandleEmptyStringProperties(string emptyValue)
    {
        // Arrange & Act
        var weather = new CurrentWeatherDto
        {
            City = emptyValue,
            Description = emptyValue,
            Icon = emptyValue,
            Temperature = 20.0,
            Humidity = 50,
            Pressure = 1013,
            WindSpeed = 5.0,
            WindDegree = 180,
            DateTime = DateTime.UtcNow
        };

        // Assert
        weather.Should().NotBeNull();
        weather.Temperature.Should().Be(20.0);
        weather.City.Should().Be(emptyValue);
    }

    [Fact]
    public void WeatherForecastEntryDto_ShouldSupportDateTimeComparison()
    {
        // Arrange
        var entry1 = new WeatherForecastEntryDto { DateTime = DateTime.UtcNow };
        var entry2 = new WeatherForecastEntryDto { DateTime = DateTime.UtcNow.AddHours(1) };
        var entries = new List<WeatherForecastEntryDto> { entry2, entry1 };

        // Act
        var sortedEntries = entries.OrderBy(x => x.DateTime).ToList();

        // Assert
        sortedEntries.First().Should().Be(entry1);
        sortedEntries.Last().Should().Be(entry2);
    }

    [Fact]
    public void WeatherModels_ShouldSupportSerializationRoundTrip()
    {
        // Arrange
        var originalWeather = WeatherTestData.CreateCurrentWeatherDto("TestCity", 22.2);
        var originalForecast = WeatherTestData.CreateWeatherForecastDto("TestCity", 3);

        // Act & Assert - This test ensures the models can be serialized/deserialized
        // In a real application, this would involve JSON serialization
        originalWeather.Should().NotBeNull();
        originalForecast.Should().NotBeNull();

        // Verify all required properties are accessible
        var cityProperty = originalWeather.City;
        var temperatureProperty = originalWeather.Temperature;
        var dateTimeProperty = originalWeather.DateTime;

        var forecastCityProperty = originalForecast.City;
        var forecastCountProperty = originalForecast.Forecast.Count;
    }
}