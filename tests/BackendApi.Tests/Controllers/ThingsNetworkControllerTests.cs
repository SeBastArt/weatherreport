using Application.Interfaces;
using BackendApi.Controllers;
using BackendApi.Models;
using BackendApi.Services;
using BackendApi.Tests.TestData;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace BackendApi.Tests.Controllers;

public class ThingsNetworkControllerTests : TestBase
{
    private readonly ThingsNetworkController _controller;
    private readonly Mock<IInfluxDbService> _mockInfluxDbService;
    private readonly Mock<IWeatherCacheService> _mockWeatherCacheService;

    public ThingsNetworkControllerTests()
    {
        _mockInfluxDbService = CreateMock<IInfluxDbService>();
        _mockWeatherCacheService = CreateMock<IWeatherCacheService>();

        _controller = new ThingsNetworkController(
            _mockInfluxDbService.Object,
            Configuration,
            _mockWeatherCacheService.Object
        );
    }

    [Theory]
    [InlineData("0004A30B001FB02B")]
    [InlineData("A84041000181854C")]
    public async Task GetTemperature_WithValidEui_ReturnsOkWithTemperature(string eui)
    {
        // Arrange
        const double expectedTemperature = 23.5;
        _mockInfluxDbService
            .Setup(x => x.GetTemperature(eui))
            .ReturnsAsync(expectedTemperature);

        // Act
        var result = await _controller.GetTemperature(eui);

        // Assert
        result.Should().NotBeNull();
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().Be(expectedTemperature);

        _mockInfluxDbService.Verify(x => x.GetTemperature(eui), Times.Once);
    }

    [Fact]
    public async Task GetTemperature_WithEmptyEui_ReturnsNoContent()
    {
        // Act
        var result = await _controller.GetTemperature("");

        // Assert
        result.Result.Should().BeOfType<NoContentResult>();
        _mockInfluxDbService.Verify(x => x.GetTemperature(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task GetTemperature_WithNullEui_ReturnsNoContent()
    {
        // Act
        var result = await _controller.GetTemperature();

        // Assert
        result.Result.Should().BeOfType<NoContentResult>();
        _mockInfluxDbService.Verify(x => x.GetTemperature(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task GetHumidity_WithValidEui_ReturnsOkWithHumidity()
    {
        // Arrange
        const string eui = "0004A30B001FB02B";
        const double expectedHumidity = 65.5;
        _mockInfluxDbService
            .Setup(x => x.GetHumidity(eui))
            .ReturnsAsync(expectedHumidity);

        // Act
        var result = await _controller.GetHumidity(eui);

        // Assert
        result.Should().NotBeNull();
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().Be(expectedHumidity);
    }

    [Fact]
    public async Task GetBattery_WithValidEui_ReturnsOkWithBattery()
    {
        // Arrange
        const string eui = "0004A30B001FB02B";
        const double expectedBattery = 3.7;
        _mockInfluxDbService
            .Setup(x => x.GetBattery(eui))
            .ReturnsAsync(expectedBattery);

        // Act
        var result = await _controller.GetBattery(eui);

        // Assert
        result.Should().NotBeNull();
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().Be(expectedBattery);
    }

    [Fact]
    public async Task GetHumidity_WithNoData_ReturnsNotFound()
    {
        // Arrange
        const string eui = "0004A30B001FB02B";
        _mockInfluxDbService
            .Setup(x => x.GetHumidity(eui))
            .ReturnsAsync((double?)null);

        // Act
        var result = await _controller.GetHumidity(eui);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task GetBattery_WithNoData_ReturnsNotFound()
    {
        // Arrange
        const string eui = "0004A30B001FB02B";
        _mockInfluxDbService
            .Setup(x => x.GetBattery(eui))
            .ReturnsAsync((double?)null);

        // Act
        var result = await _controller.GetBattery(eui);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task GetHumidity_WithEmptyEui_ReturnsNoContent()
    {
        // Act
        var result = await _controller.GetHumidity("");

        // Assert
        result.Result.Should().BeOfType<NoContentResult>();
        _mockInfluxDbService.Verify(x => x.GetHumidity(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task GetBattery_WithEmptyEui_ReturnsNoContent()
    {
        // Act
        var result = await _controller.GetBattery("");

        // Assert
        result.Result.Should().BeOfType<NoContentResult>();
        _mockInfluxDbService.Verify(x => x.GetBattery(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task GetTemperature_WithNoData_ReturnsNotFound()
    {
        // Arrange
        const string eui = "0004A30B001FB02B";
        _mockInfluxDbService
            .Setup(x => x.GetTemperature(eui))
            .ReturnsAsync((double?)null);

        // Act
        var result = await _controller.GetTemperature(eui);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task GetTemperaturesOfToday_WithValidEui_ReturnsOkWithTemperatureList()
    {
        // Arrange
        const string eui = "0004A30B001FB02B";
        var expectedTemperatures = WeatherTestData.CreateTemperatureList();
        _mockInfluxDbService
            .Setup(x => x.GetTemperaturesOfToday(eui))
            .ReturnsAsync(expectedTemperatures);

        // Act
        var result = await _controller.GetTemperaturesOfToday(eui);

        // Assert
        result.Should().NotBeNull();
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var temperatures = okResult.Value.Should().BeAssignableTo<List<double>>().Subject;
        temperatures.Should().HaveCount(24);
        temperatures.Should().BeEquivalentTo(expectedTemperatures);
    }

    [Fact]
    public async Task GetCurrentWeather_WithAvailableData_ReturnsOkWithWeatherData()
    {
        // Arrange
        var expectedWeather = WeatherTestData.CreateCurrentWeatherDto();
        _mockWeatherCacheService
            .Setup(x => x.GetCurrentWeatherAsync())
            .ReturnsAsync(expectedWeather);

        // Act
        var result = await _controller.GetCurrentWeather();

        // Assert
        result.Should().NotBeNull();
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var weather = okResult.Value.Should().BeAssignableTo<CurrentWeatherDto>().Subject;
        weather.Should().BeEquivalentTo(expectedWeather);
    }

    [Fact]
    public async Task GetCurrentWeather_WithNoData_ReturnsNotFound()
    {
        // Arrange
        _mockWeatherCacheService
            .Setup(x => x.GetCurrentWeatherAsync())
            .ReturnsAsync((CurrentWeatherDto?)null);

        // Act
        var result = await _controller.GetCurrentWeather();

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task GetWeatherForecast_WithAvailableData_ReturnsOkWithForecastData()
    {
        // Arrange
        var expectedForecast = WeatherTestData.CreateWeatherForecastDto();
        _mockWeatherCacheService
            .Setup(x => x.GetWeatherForecastAsync())
            .ReturnsAsync(expectedForecast);

        // Act
        var result = await _controller.GetWeatherForecast();

        // Assert
        result.Should().NotBeNull();
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var forecast = okResult.Value.Should().BeAssignableTo<WeatherForecastDto>().Subject;
        forecast.Should().BeEquivalentTo(expectedForecast);
    }

    [Theory]
    [InlineData(5)]
    [InlineData(15)]
    [InlineData(24)]
    public async Task GetNextHourlyForecast_WithHoursParameter_ReturnsCorrectNumberOfEntries(int hours)
    {
        // Arrange
        var expectedForecast = WeatherTestData.CreateWeatherForecastDto("TestCity", hours).Forecast;
        _mockWeatherCacheService
            .Setup(x => x.GetNextHourlyForecastAsync(hours))
            .ReturnsAsync(expectedForecast);

        // Act
        var result = await _controller.GetNextHourlyForecast(hours);

        // Assert
        result.Should().NotBeNull();
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var forecast = okResult.Value.Should().BeAssignableTo<List<WeatherForecastEntryDto>>().Subject;
        forecast.Should().HaveCount(hours);
    }

    [Fact]
    public async Task GetNext5HourlyForecast_ReturnsExactly5Entries()
    {
        // Arrange
        var expectedForecast = WeatherTestData.CreateWeatherForecastDto().Forecast.Take(5).ToList();
        _mockWeatherCacheService
            .Setup(x => x.GetNextHourlyForecastAsync(5))
            .ReturnsAsync(expectedForecast);

        // Act
        var result = await _controller.GetNext5HourlyForecast();

        // Assert
        result.Should().NotBeNull();
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var forecast = okResult.Value.Should().BeAssignableTo<List<WeatherForecastEntryDto>>().Subject;
        forecast.Should().HaveCount(5);
    }
}