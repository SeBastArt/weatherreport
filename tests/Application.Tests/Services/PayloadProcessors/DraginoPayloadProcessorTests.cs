using System.Text.Json;
using Application.DataTransferObjects;
using Application.Services.PayloadProcessors;
using FluentAssertions;
using Xunit;

namespace Application.Tests.Services.PayloadProcessors;

public class DraginoPayloadProcessorTests
{
    private readonly DraginoPayloadProcessor _processor;

    public DraginoPayloadProcessorTests()
    {
        _processor = new DraginoPayloadProcessor();
    }

    [Theory]
    [InlineData("dragino-sensor-1", true)]
    [InlineData("device-dragino-temp", true)]
    [InlineData("dragino_device", true)]
    [InlineData("dragino", true)]
    [InlineData("test-dragino-test", true)]
    public void CanProcess_WithDraginoDeviceId_ReturnsTrue(string deviceId, bool expected)
    {
        // Act
        var result = _processor.CanProcess(deviceId);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("decentlab-sensor", false)]
    [InlineData("liard-device", false)]
    [InlineData("unknown-device", false)]
    [InlineData("", false)]
    public void CanProcess_WithNonDraginoDeviceId_ReturnsFalse(string deviceId, bool expected)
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
    public void ProcessPayload_WithValidDraginoPayload_SetsTemperatureAndBattery()
    {
        // Arrange
        var draginoData = new { Temperatur = 23.456, Battery = 3.789 };
        var jsonPayload = JsonSerializer.SerializeToElement(draginoData);
        var weatherDataPoint = new WeatherDataPoint();

        // Act
        _processor.ProcessPayload(jsonPayload, weatherDataPoint);

        // Assert
        weatherDataPoint.Temperature.Should().Be(23.46); // Rounded to 2 decimal places
        weatherDataPoint.Battery.Should().Be(3.79); // Rounded to 2 decimal places
    }

    [Fact]
    public void ProcessPayload_WithZeroValues_SetsCorrectValues()
    {
        // Arrange
        var draginoData = new { Temperatur = 0.0, Battery = 0.0 };
        var jsonPayload = JsonSerializer.SerializeToElement(draginoData);
        var weatherDataPoint = new WeatherDataPoint();

        // Act
        _processor.ProcessPayload(jsonPayload, weatherDataPoint);

        // Assert
        weatherDataPoint.Temperature.Should().Be(0.0);
        weatherDataPoint.Battery.Should().Be(0.0);
    }

    [Fact]
    public void ProcessPayload_WithNegativeTemperature_SetsCorrectValue()
    {
        // Arrange
        var draginoData = new { Temperatur = -15.678, Battery = 3.2 };
        var jsonPayload = JsonSerializer.SerializeToElement(draginoData);
        var weatherDataPoint = new WeatherDataPoint();

        // Act
        _processor.ProcessPayload(jsonPayload, weatherDataPoint);

        // Assert
        weatherDataPoint.Temperature.Should().Be(-15.68);
        weatherDataPoint.Battery.Should().Be(3.2);
    }

    [Fact]
    public void ProcessPayload_WithHighPrecisionValues_RoundsCorrectly()
    {
        // Arrange
        var draginoData = new { Temperatur = 25.999999, Battery = 4.555555 };
        var jsonPayload = JsonSerializer.SerializeToElement(draginoData);
        var weatherDataPoint = new WeatherDataPoint();

        // Act
        _processor.ProcessPayload(jsonPayload, weatherDataPoint);

        // Assert
        weatherDataPoint.Temperature.Should().Be(26.0);
        weatherDataPoint.Battery.Should().Be(4.56);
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
        weatherDataPoint.Battery.Should().Be(0);
    }

    [Fact]
    public void ProcessPayload_WithPartialData_ProcessesAvailableFields()
    {
        // Arrange
        var partialData = new { Temperatur = 22.5 }; // Missing Battery
        var jsonPayload = JsonSerializer.SerializeToElement(partialData);
        var weatherDataPoint = new WeatherDataPoint();

        // Act
        _processor.ProcessPayload(jsonPayload, weatherDataPoint);

        // Assert
        weatherDataPoint.Temperature.Should().Be(22.5);
        weatherDataPoint.Battery.Should().Be(0); // Default value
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
}