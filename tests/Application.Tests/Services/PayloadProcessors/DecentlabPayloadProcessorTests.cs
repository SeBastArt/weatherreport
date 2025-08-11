using System.Text.Json;
using Application.DataTransferObjects;
using Application.Services.PayloadProcessors;
using FluentAssertions;
using Xunit;

namespace Application.Tests.Services.PayloadProcessors;

public class DecentlabPayloadProcessorTests
{
    private readonly DecentlabPayloadProcessor _processor;

    public DecentlabPayloadProcessorTests()
    {
        _processor = new DecentlabPayloadProcessor();
    }

    [Theory]
    [InlineData("decentlab-sensor-1", true)]
    [InlineData("device-decentlab-temp", true)]
    [InlineData("decentlab_device", true)]
    [InlineData("decentlab", true)]
    [InlineData("test-decentlab-test", true)]
    public void CanProcess_WithDecentlabDeviceId_ReturnsTrue(string deviceId, bool expected)
    {
        // Act
        var result = _processor.CanProcess(deviceId);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("dragino-sensor", false)]
    [InlineData("liard-device", false)]
    [InlineData("unknown-device", false)]
    [InlineData("", false)]
    public void CanProcess_WithNonDecentlabDeviceId_ReturnsFalse(string deviceId, bool expected)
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
    public void ProcessPayload_WithValidDecentlabPayload_SetsTemperatureAndBattery()
    {
        // Arrange
        var decentlabData = new
        {
            temperature = new { value = 24.567 },
            battery_voltage = new { value = 3.85 },
            device_id = 1234,
            protocol_version = 2
        };
        var jsonPayload = JsonSerializer.SerializeToElement(decentlabData);
        var weatherDataPoint = new WeatherDataPoint();

        // Act
        _processor.ProcessPayload(jsonPayload, weatherDataPoint);

        // Assert
        weatherDataPoint.Temperature.Should().Be(24.57); // Rounded to 2 decimal places
        weatherDataPoint.Battery.Should().Be(3.85); // Rounded to 2 decimal places
        weatherDataPoint.Humidity.Should().Be(0); // Not set by decentlab processor
    }

    [Fact]
    public void ProcessPayload_WithZeroValues_SetsCorrectValues()
    {
        // Arrange
        var decentlabData = new
        {
            temperature = new { value = 0.0 },
            battery_voltage = new { value = 0.0 },
            device_id = 0,
            protocol_version = 2
        };
        var jsonPayload = JsonSerializer.SerializeToElement(decentlabData);
        var weatherDataPoint = new WeatherDataPoint();

        // Act
        _processor.ProcessPayload(jsonPayload, weatherDataPoint);

        // Assert
        weatherDataPoint.Temperature.Should().Be(0.0);
        weatherDataPoint.Battery.Should().Be(0.0);
        weatherDataPoint.Humidity.Should().Be(0); // Not set by decentlab processor
    }

    [Fact]
    public void ProcessPayload_WithNegativeTemperature_SetsCorrectValue()
    {
        // Arrange
        var decentlabData = new
        {
            temperature = new { value = -10.123 },
            battery_voltage = new { value = 3.2 },
            device_id = 1234,
            protocol_version = 2
        };
        var jsonPayload = JsonSerializer.SerializeToElement(decentlabData);
        var weatherDataPoint = new WeatherDataPoint();

        // Act
        _processor.ProcessPayload(jsonPayload, weatherDataPoint);

        // Assert
        weatherDataPoint.Temperature.Should().Be(-10.12);
        weatherDataPoint.Battery.Should().Be(3.2);
        weatherDataPoint.Humidity.Should().Be(0);
    }

    [Fact]
    public void ProcessPayload_WithHighPrecisionValues_RoundsCorrectly()
    {
        // Arrange
        var decentlabData = new
        {
            temperature = new { value = 22.999999 },
            battery_voltage = new { value = 4.555555 },
            device_id = 1234,
            protocol_version = 2
        };
        var jsonPayload = JsonSerializer.SerializeToElement(decentlabData);
        var weatherDataPoint = new WeatherDataPoint();

        // Act
        _processor.ProcessPayload(jsonPayload, weatherDataPoint);

        // Assert
        weatherDataPoint.Temperature.Should().Be(23.0);
        weatherDataPoint.Battery.Should().Be(4.56);
        weatherDataPoint.Humidity.Should().Be(0);
    }

    [Fact]
    public void ProcessPayload_WithEmptyPayload_ThrowsNullReference()
    {
        // Arrange
        var emptyData = new { };
        var jsonPayload = JsonSerializer.SerializeToElement(emptyData);
        var weatherDataPoint = new WeatherDataPoint();

        // Act & Assert
        var act = () => _processor.ProcessPayload(jsonPayload, weatherDataPoint);
        act.Should().Throw<NullReferenceException>();
    }

    [Fact]
    public void ProcessPayload_WithPartialData_ThrowsNullReference()
    {
        // Arrange
        var partialData = new { temperature = new { value = 22.5 } }; // Missing battery
        var jsonPayload = JsonSerializer.SerializeToElement(partialData);
        var weatherDataPoint = new WeatherDataPoint();

        // Act & Assert
        var act = () => _processor.ProcessPayload(jsonPayload, weatherDataPoint);
        act.Should().Throw<NullReferenceException>();
    }

    [Fact]
    public void ProcessPayload_WithOnlyBatteryData_ThrowsNullReference()
    {
        // Arrange
        var partialData = new { battery_voltage = new { value = 3.7 } };
        var jsonPayload = JsonSerializer.SerializeToElement(partialData);
        var weatherDataPoint = new WeatherDataPoint();

        // Act & Assert
        var act = () => _processor.ProcessPayload(jsonPayload, weatherDataPoint);
        act.Should().Throw<NullReferenceException>();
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

    [Fact]
    public void ProcessPayload_WithNullTemperature_ThrowsNullReference()
    {
        // Arrange
        var dataWithNullTemp = new
        {
            temperature = (object?)null,
            battery_voltage = new { value = 3.5 },
            device_id = 1234,
            protocol_version = 2
        };
        var jsonPayload = JsonSerializer.SerializeToElement(dataWithNullTemp);
        var weatherDataPoint = new WeatherDataPoint();

        // Act & Assert
        var act = () => _processor.ProcessPayload(jsonPayload, weatherDataPoint);
        act.Should().Throw<NullReferenceException>();
    }

    [Theory]
    [InlineData(1.0)]
    [InlineData(2.5)]
    [InlineData(3.7)]
    [InlineData(4.2)]
    public void ProcessPayload_WithDifferentBatteryValues_ProcessesCorrectly(double batteryValue)
    {
        // Arrange
        var decentlabData = new
        {
            temperature = new { value = 20.0 },
            battery_voltage = new { value = batteryValue }
        };
        var jsonPayload = JsonSerializer.SerializeToElement(decentlabData);
        var weatherDataPoint = new WeatherDataPoint();

        // Act
        _processor.ProcessPayload(jsonPayload, weatherDataPoint);

        // Assert
        weatherDataPoint.Battery.Should().Be(Math.Round(batteryValue, 2));
    }
}