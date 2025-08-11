using System.Net;
using System.Text;
using System.Text.Json;
using Frontend.Models;
using Frontend.Services;
using Microsoft.Extensions.Configuration;
using Moq;
using Moq.Protected;

namespace Frontend.Tests.Services;

[TestClass]
public class WeatherServiceTests
{
    private Mock<IConfiguration> _configurationMock = null!;
    private HttpClient _httpClient = null!;
    private Mock<HttpMessageHandler> _httpMessageHandlerMock = null!;
    private WeatherService _weatherService = null!;

    [TestInitialize]
    public void Setup()
    {
        _httpMessageHandlerMock = new Mock<HttpMessageHandler>();
        _httpClient = new HttpClient(_httpMessageHandlerMock.Object);
        _configurationMock = new Mock<IConfiguration>();

        // Setup default configuration
        _configurationMock.Setup(c => c["BackendApi:BaseUrl"])
            .Returns("https://api.example.com");

        _weatherService = new WeatherService(_httpClient, _configurationMock.Object);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _httpClient?.Dispose();
    }

    [TestMethod]
    public void Constructor_WithValidConfiguration_InitializesCorrectly()
    {
        // Arrange
        var config = new Mock<IConfiguration>();
        config.Setup(c => c["BackendApi:BaseUrl"]).Returns("https://test.com");

        // Act & Assert
        var service = new WeatherService(_httpClient, config.Object);
        Assert.IsNotNull(service);
    }

    [TestMethod]
    public void Constructor_WithAlternativeConfigKey_UsesCorrectUrl()
    {
        // Arrange
        var config = new Mock<IConfiguration>();
        config.Setup(c => c["BackendApi:BaseUrl"]).Returns((string?)null);
        config.Setup(c => c["BackendApi:Url"]).Returns("https://alternative.com");

        // Act & Assert
        var service = new WeatherService(_httpClient, config.Object);
        Assert.IsNotNull(service);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void Constructor_WithoutConfiguration_ThrowsException()
    {
        // Arrange
        var config = new Mock<IConfiguration>();
        config.Setup(c => c["BackendApi:BaseUrl"]).Returns((string?)null);
        config.Setup(c => c["BackendApi:Url"]).Returns((string?)null);

        // Act
        new WeatherService(_httpClient, config.Object);
    }

    [TestMethod]
    public async Task GetCurrentWeatherAsync_WithValidResponse_ReturnsWeatherData()
    {
        // Arrange
        var expectedWeather = new CurrentWeatherDto
        {
            Temperature = 23.5,
            Humidity = 65,
            Description = "Partly cloudy",
            Icon = "02d",
            City = "Test City"
        };

        var json = JsonSerializer.Serialize(expectedWeather);
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.RequestUri!.ToString().Contains("/api/ThingsNetwork/GetCurrentWeather")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _weatherService.GetCurrentWeatherAsync();

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(expectedWeather.Temperature, result.Temperature);
        Assert.AreEqual(expectedWeather.Humidity, result.Humidity);
        Assert.AreEqual(expectedWeather.Description, result.Description);
        Assert.AreEqual(expectedWeather.Icon, result.Icon);
        Assert.AreEqual(expectedWeather.City, result.City);
    }

    [TestMethod]
    public async Task GetWeatherForecastAsync_WithValidResponse_ReturnsForecastData()
    {
        // Arrange
        var expectedForecast = new WeatherForecastDto
        {
            City = "Test City",
            Forecast = new List<WeatherForecastEntryDto>
            {
                new() { DateTime = DateTime.Today, Temperature = 25.3, Humidity = 60, Description = "Sunny" },
                new()
                {
                    DateTime = DateTime.Today.AddDays(1), Temperature = 22.8, Humidity = 70, Description = "Cloudy"
                }
            }
        };

        var json = JsonSerializer.Serialize(expectedForecast);
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.RequestUri!.ToString().Contains("/api/ThingsNetwork/GetWeatherForecast")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _weatherService.GetWeatherForecastAsync();

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Forecast.Count);
        Assert.AreEqual(expectedForecast.Forecast[0].Temperature, result.Forecast[0].Temperature);
        Assert.AreEqual(expectedForecast.Forecast[1].Description, result.Forecast[1].Description);
    }

    [TestMethod]
    public async Task GetHourlyForecastAsync_WithDefaultHours_RequestsCorrectUrl()
    {
        // Arrange
        var expectedForecast = new List<WeatherForecastEntryDto>
        {
            new() { DateTime = DateTime.Now, Temperature = 20.5, Humidity = 60, Description = "Clear" }
        };

        var json = JsonSerializer.Serialize(expectedForecast);
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.RequestUri!.ToString().Contains("/api/ThingsNetwork/GetNextHourlyForecast?hours=15")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _weatherService.GetHourlyForecastAsync();

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(expectedForecast[0].Temperature, result[0].Temperature);
    }

    [TestMethod]
    public async Task GetHourlyForecastAsync_WithCustomHours_RequestsCorrectUrl()
    {
        // Arrange
        var customHours = 24;
        var expectedForecast = new List<WeatherForecastEntryDto>();

        var json = JsonSerializer.Serialize(expectedForecast);
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.RequestUri!.ToString()
                        .Contains($"/api/ThingsNetwork/GetNextHourlyForecast?hours={customHours}")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _weatherService.GetHourlyForecastAsync(customHours);

        // Assert
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public async Task GetCurrentTemperatureAsync_WithValidEui_ReturnsTemperature()
    {
        // Arrange
        var eui = "test-device-eui";
        var expectedTemperature = 22.7;

        var json = JsonSerializer.Serialize(expectedTemperature);
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.RequestUri!.ToString().Contains($"/api/ThingsNetwork/GetTemperature?eui={eui}")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _weatherService.GetCurrentTemperatureAsync(eui);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(expectedTemperature, result.Value);
    }

    [TestMethod]
    public async Task GetTemperaturesOfTodayAsync_WithValidEui_ReturnsTemperatureList()
    {
        // Arrange
        var eui = "test-device-eui";
        var expectedTemperatures = new List<double> { 18.5, 20.2, 22.1, 24.3, 23.8 };

        var json = JsonSerializer.Serialize(expectedTemperatures);
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.RequestUri!.ToString().Contains($"/api/ThingsNetwork/GetTemperaturesOfToday?eui={eui}")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _weatherService.GetTemperaturesOfTodayAsync(eui);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(expectedTemperatures.Count, result.Count);
        CollectionAssert.AreEqual(expectedTemperatures, result);
    }

    [TestMethod]
    [ExpectedException(typeof(HttpRequestException))]
    public async Task GetCurrentWeatherAsync_WithHttpError_ThrowsException()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.InternalServerError);

        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        await _weatherService.GetCurrentWeatherAsync();
    }

    [TestMethod]
    [ExpectedException(typeof(HttpRequestException))]
    public async Task GetWeatherForecastAsync_WithHttpError_ThrowsException()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.NotFound);

        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        await _weatherService.GetWeatherForecastAsync();
    }

    [TestMethod]
    public async Task GetCurrentWeatherAsync_WithNullResponse_ReturnsNull()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("null", Encoding.UTF8, "application/json")
        };

        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _weatherService.GetCurrentWeatherAsync();

        // Assert
        Assert.IsNull(result);
    }

    [TestMethod]
    [ExpectedException(typeof(JsonException))]
    public async Task GetCurrentTemperatureAsync_WithNullResponse_ThrowsJsonException()
    {
        // Arrange
        var eui = "test-eui";
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("null", Encoding.UTF8, "application/json")
        };

        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        await _weatherService.GetCurrentTemperatureAsync(eui);

        // Should throw JsonException because service tries to deserialize null to double
    }

    [TestMethod]
    public async Task GetHourlyForecastAsync_WithEmptyResponse_ReturnsEmptyList()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("[]", Encoding.UTF8, "application/json")
        };

        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _weatherService.GetHourlyForecastAsync();

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    [DataRow(1)]
    [DataRow(12)]
    [DataRow(24)]
    [DataRow(48)]
    public async Task GetHourlyForecastAsync_WithDifferentHours_MakesCorrectRequest(int hours)
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("[]", Encoding.UTF8, "application/json")
        };

        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.RequestUri!.ToString().Contains($"hours={hours}")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _weatherService.GetHourlyForecastAsync(hours);

        // Assert
        Assert.IsNotNull(result);

        // Verify the correct URL was called
        _httpMessageHandlerMock.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.RequestUri!.ToString().Contains($"hours={hours}")),
            ItExpr.IsAny<CancellationToken>());
    }
}