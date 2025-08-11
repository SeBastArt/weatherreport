using Application.DataTransferObjects;
using FluentAssertions;
using Xunit;

namespace Application.Tests.DataTransferObjects;

public class WeatherDataPointTests
{
    [Fact]
    public void WeatherDataPoint_DefaultConstructor_SetsDefaultValues()
    {
        // Act
        var weatherDataPoint = new WeatherDataPoint();

        // Assert
        weatherDataPoint.Time.Should().Be(default);
        weatherDataPoint.Temperature.Should().Be(0);
        weatherDataPoint.Humidity.Should().Be(0);
        weatherDataPoint.Battery.Should().Be(0);
        weatherDataPoint.DevEui.Should().BeNull();
        weatherDataPoint.DeviceId.Should().BeNull();
    }

    [Fact]
    public void WeatherDataPoint_WithInitValues_SetsPropertiesCorrectly()
    {
        // Arrange
        var time = DateTime.UtcNow;
        var devEui = "test-dev-eui";
        var deviceId = "test-device-id";

        // Act
        var weatherDataPoint = new WeatherDataPoint
        {
            Time = time,
            Temperature = 23.5,
            Humidity = 65.0,
            Battery = 85.2,
            DevEui = devEui,
            DeviceId = deviceId
        };

        // Assert
        weatherDataPoint.Time.Should().Be(time);
        weatherDataPoint.Temperature.Should().Be(23.5);
        weatherDataPoint.Humidity.Should().Be(65.0);
        weatherDataPoint.Battery.Should().Be(85.2);
        weatherDataPoint.DevEui.Should().Be(devEui);
        weatherDataPoint.DeviceId.Should().Be(deviceId);
    }

    [Fact]
    public void WeatherDataPoint_SetTemperature_CanBeModified()
    {
        // Arrange
        var weatherDataPoint = new WeatherDataPoint();

        // Act
        weatherDataPoint.Temperature = 25.7;

        // Assert
        weatherDataPoint.Temperature.Should().Be(25.7);
    }

    [Fact]
    public void WeatherDataPoint_SetHumidity_CanBeModified()
    {
        // Arrange
        var weatherDataPoint = new WeatherDataPoint();

        // Act
        weatherDataPoint.Humidity = 70.5;

        // Assert
        weatherDataPoint.Humidity.Should().Be(70.5);
    }

    [Fact]
    public void WeatherDataPoint_SetBattery_CanBeModified()
    {
        // Arrange
        var weatherDataPoint = new WeatherDataPoint();

        // Act
        weatherDataPoint.Battery = 92.3;

        // Assert
        weatherDataPoint.Battery.Should().Be(92.3);
    }

    [Fact]
    public void WeatherDataPoint_TimeProperty_IsInitOnly()
    {
        // Arrange
        var time1 = DateTime.UtcNow;
        var time2 = DateTime.UtcNow.AddHours(1);

        // Act
        var weatherDataPoint = new WeatherDataPoint { Time = time1 };

        // Assert
        weatherDataPoint.Time.Should().Be(time1);

        // Note: Cannot reassign Time after initialization due to init-only setter
        // weatherDataPoint.Time = time2; // This would not compile
    }

    [Fact]
    public void WeatherDataPoint_DevEuiProperty_IsInitOnly()
    {
        // Arrange
        var devEui = "original-dev-eui";

        // Act
        var weatherDataPoint = new WeatherDataPoint { DevEui = devEui };

        // Assert
        weatherDataPoint.DevEui.Should().Be(devEui);

        // Note: Cannot reassign DevEui after initialization due to init-only setter
        // weatherDataPoint.DevEui = "new-dev-eui"; // This would not compile
    }

    [Fact]
    public void WeatherDataPoint_DeviceIdProperty_IsInitOnly()
    {
        // Arrange
        var deviceId = "original-device-id";

        // Act
        var weatherDataPoint = new WeatherDataPoint { DeviceId = deviceId };

        // Assert
        weatherDataPoint.DeviceId.Should().Be(deviceId);

        // Note: Cannot reassign DeviceId after initialization due to init-only setter
        // weatherDataPoint.DeviceId = "new-device-id"; // This would not compile
    }

    [Theory]
    [InlineData(-40.5, 0, 0)]
    [InlineData(0, 0, 0)]
    [InlineData(23.45, 65.2, 89.7)]
    [InlineData(50.0, 100.0, 100.0)]
    public void WeatherDataPoint_WithVariousValues_StoresCorrectly(double temperature, double humidity, double battery)
    {
        // Act
        var weatherDataPoint = new WeatherDataPoint
        {
            Temperature = temperature,
            Humidity = humidity,
            Battery = battery
        };

        // Assert
        weatherDataPoint.Temperature.Should().Be(temperature);
        weatherDataPoint.Humidity.Should().Be(humidity);
        weatherDataPoint.Battery.Should().Be(battery);
    }

    [Fact]
    public void WeatherDataPoint_NullStringValues_HandledCorrectly()
    {
        // Act
        var weatherDataPoint = new WeatherDataPoint
        {
            DevEui = null,
            DeviceId = null
        };

        // Assert
        weatherDataPoint.DevEui.Should().BeNull();
        weatherDataPoint.DeviceId.Should().BeNull();
    }

    [Fact]
    public void WeatherDataPoint_EmptyStringValues_HandledCorrectly()
    {
        // Act
        var weatherDataPoint = new WeatherDataPoint
        {
            DevEui = string.Empty,
            DeviceId = string.Empty
        };

        // Assert
        weatherDataPoint.DevEui.Should().Be(string.Empty);
        weatherDataPoint.DeviceId.Should().Be(string.Empty);
    }
}