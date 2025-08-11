using System.Text.Json;
using Application.DataTransferObjects;
using Application.Services.PayloadProcessors;
using FluentAssertions;
using Xunit;

namespace Application.Tests.Services.PayloadProcessors;

public class LiardPayloadProcessorTests
{
    private readonly LiardPayloadProcessor _processor;

    public LiardPayloadProcessorTests()
    {
        _processor = new LiardPayloadProcessor();
    }

    [Theory]
    [InlineData("liard-sensor-1", true)]
    [InlineData("device-liard-temp", true)]
    [InlineData("liard_device", true)]
    [InlineData("liard", true)]
    [InlineData("test-liard-test", true)]
    public void CanProcess_WithLiardDeviceId_ReturnsTrue(string deviceId, bool expected)
    {
        // Act
        var result = _processor.CanProcess(deviceId);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("dragino-sensor", false)]
    [InlineData("decentlab-device", false)]
    [InlineData("unknown-device", false)]
    [InlineData("", false)]
    public void CanProcess_WithNonLiardDeviceId_ReturnsFalse(string deviceId, bool expected)
    {
        // Act
        var result = _processor.CanProcess(deviceId);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void CanProcess_WithNullDeviceId_ReturnsFalse()
    {
        // Act
        var result = _processor.CanProcess(null);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void ProcessPayload_WithValidLiardPayload_SetsTemperatureHumidityAndBattery()
    {
        // Arrange
        var liardData = new
        {
            temperature_1 = 19.876,
            relative_humidity_2 = 72.0,
            analog_in_3 = 925.0
        };
        var jsonPayload = JsonSerializer.SerializeToElement(liardData);
        var weatherDataPoint = new WeatherDataPoint();

        // Act
        _processor.ProcessPayload(jsonPayload, weatherDataPoint);

        // Assert
        weatherDataPoint.Temperature.Should().Be(19.88); // Rounded to 2 decimal places
        weatherDataPoint.Humidity.Should().Be(72.0);
        weatherDataPoint.Battery.Should().Be(925.0); // Direct value from analog_in_3
    }

    [Fact]
    public void ProcessPayload_WithZeroValues_SetsCorrectValues()
    {
        // Arrange
        var liardData = new
        {
            temperature_1 = 0.0,
            relative_humidity_2 = 0.0,
            analog_in_3 = 0.0
        };
        var jsonPayload = JsonSerializer.SerializeToElement(liardData);
        var weatherDataPoint = new WeatherDataPoint();

        // Act
        _processor.ProcessPayload(jsonPayload, weatherDataPoint);

        // Assert
        weatherDataPoint.Temperature.Should().Be(0.0);
        weatherDataPoint.Humidity.Should().Be(0.0);
        weatherDataPoint.Battery.Should().Be(0.0);
    }

    [Fact]
    public void ProcessPayload_WithNegativeTemperature_SetsCorrectValue()
    {
        // Arrange
        var liardData = new
        {
            temperature_1 = -5.432,
            relative_humidity_2 = 85.0,
            analog_in_3 = 820.0
        };
        var jsonPayload = JsonSerializer.SerializeToElement(liardData);
        var weatherDataPoint = new WeatherDataPoint();

        // Act
        _processor.ProcessPayload(jsonPayload, weatherDataPoint);

        // Assert
        weatherDataPoint.Temperature.Should().Be(-5.43);
        weatherDataPoint.Humidity.Should().Be(85.0);
        weatherDataPoint.Battery.Should().Be(820.0);
    }

    [Fact]
    public void ProcessPayload_WithHighPrecisionValues_RoundsCorrectly()
    {
        // Arrange
        var liardData = new
        {
            temperature_1 = 18.555555,
            relative_humidity_2 = 95.0,
            analog_in_3 = 1234.0
        };
        var jsonPayload = JsonSerializer.SerializeToElement(liardData);
        var weatherDataPoint = new WeatherDataPoint();

        // Act
        _processor.ProcessPayload(jsonPayload, weatherDataPoint);

        // Assert
        weatherDataPoint.Temperature.Should().Be(18.56);
        weatherDataPoint.Humidity.Should().Be(95.0);
        weatherDataPoint.Battery.Should().Be(1234.0);
    }

    [Fact]
    public void ProcessPayload_WithEmptyPayload_DoesNotThrow()
    {
        // Arrange
        var emptyData = new { };
        var jsonPayload = JsonSerializer.SerializeToElement(emptyData);
        var weatherDataPoint = new WeatherDataPoint();

        // Act & Assert
        var act = () => _processor.ProcessPayload(jsonPayload, weatherDataPoint);
        act.Should().NotThrow();

        // Values should remain default (0)
        weatherDataPoint.Temperature.Should().Be(0);
        weatherDataPoint.Humidity.Should().Be(0);
        weatherDataPoint.Battery.Should().Be(0);
    }

    [Fact]
    public void ProcessPayload_WithPartialData_ProcessesAvailableFields()
    {
        // Arrange
        var partialData = new { temperature_1 = 21.7 }; // Missing humidity and battery
        var jsonPayload = JsonSerializer.SerializeToElement(partialData);
        var weatherDataPoint = new WeatherDataPoint();

        // Act
        _processor.ProcessPayload(jsonPayload, weatherDataPoint);

        // Assert
        weatherDataPoint.Temperature.Should().Be(21.7);
        weatherDataPoint.Humidity.Should().Be(0); // Default value
        weatherDataPoint.Battery.Should().Be(0); // Default value
    }

    [Fact]
    public void ProcessPayload_WithOnlyBatteryData_ProcessesCorrectly()
    {
        // Arrange
        var partialData = new { analog_in_3 = 678.0 };
        var jsonPayload = JsonSerializer.SerializeToElement(partialData);
        var weatherDataPoint = new WeatherDataPoint();

        // Act
        _processor.ProcessPayload(jsonPayload, weatherDataPoint);

        // Assert
        weatherDataPoint.Temperature.Should().Be(0); // Default value
        weatherDataPoint.Humidity.Should().Be(0); // Default value
        weatherDataPoint.Battery.Should().Be(678.0);
    }

    [Fact]
    public void ProcessPayload_WithInvalidJsonStructure_ThrowsJsonException()
    {
        // Arrange
        var invalidData = "invalid json string";
        var jsonPayload = JsonSerializer.SerializeToElement(invalidData);
        var weatherDataPoint = new WeatherDataPoint();

        // Act & Assert
        var act = () => _processor.ProcessPayload(jsonPayload, weatherDataPoint);
        act.Should().Throw<JsonException>();
    }

    [Theory]
    [InlineData(100.0, 100.0)]
    [InlineData(500.0, 500.0)]
    [InlineData(1000.0, 1000.0)]
    [InlineData(1.0, 1.0)]
    [InlineData(2567.0, 2567.0)]
    public void ProcessPayload_WithDifferentAnalogValues_StoresBatteryDirectly(double analogValue,
        double expectedBattery)
    {
        // Arrange
        var liardData = new { analog_in_3 = analogValue };
        var jsonPayload = JsonSerializer.SerializeToElement(liardData);
        var weatherDataPoint = new WeatherDataPoint();

        // Act
        _processor.ProcessPayload(jsonPayload, weatherDataPoint);

        // Assert
        weatherDataPoint.Battery.Should().Be(expectedBattery);
    }

    [Fact]
    public void ProcessPayload_ComparedWithDecentlab_UsesDifferentPayloadFormat()
    {
        // This test ensures that Liard and Decentlab processors use different payload formats

        // Arrange
        var liardData = new
        {
            temperature_1 = 20.123,
            relative_humidity_2 = 60.0,
            analog_in_3 = 890.0
        };
        var jsonPayload = JsonSerializer.SerializeToElement(liardData);

        var liardWeatherDataPoint = new WeatherDataPoint();
        var decentlabWeatherDataPoint = new WeatherDataPoint();
        var decentlabProcessor = new DecentlabPayloadProcessor();

        // Act
        _processor.ProcessPayload(jsonPayload, liardWeatherDataPoint);

        // Decentlab processor should not process Liard payload correctly
        var decentlabAct = () => decentlabProcessor.ProcessPayload(jsonPayload, decentlabWeatherDataPoint);

        // Assert
        liardWeatherDataPoint.Temperature.Should().Be(20.12);
        liardWeatherDataPoint.Humidity.Should().Be(60.0);
        liardWeatherDataPoint.Battery.Should().Be(890.0);

        // Decentlab processor should throw exception when trying to process Liard data
        decentlabAct.Should().Throw<NullReferenceException>();
    }
}