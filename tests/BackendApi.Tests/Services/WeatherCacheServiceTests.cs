using System.Net;
using System.Text;
using BackendApi.Services;
using BackendApi.Tests.Fixtures;
using BackendApi.Tests.TestData;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using Xunit;

namespace BackendApi.Tests.Services;

[Collection("Database")]
public class WeatherCacheServiceTests : IClassFixture<DatabaseFixture>
{
    private readonly IConfiguration _configuration;
    private readonly DatabaseFixture _databaseFixture;
    private readonly HttpClient _httpClient;
    private readonly Mock<HttpMessageHandler> _mockHttpMessageHandler;
    private readonly Mock<ILogger<WeatherCacheService>> _mockLogger;
    private readonly WeatherCacheService _service;

    public WeatherCacheServiceTests(DatabaseFixture databaseFixture)
    {
        _databaseFixture = databaseFixture;
        _mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        _mockLogger = new Mock<ILogger<WeatherCacheService>>();

        // Create real configuration for testing
        var configData = new Dictionary<string, string>
        {
            { "OpenWeatherMap:ApiKey", "test-api-key" },
            { "WeatherCache:RefreshIntervalMinutes", "60" }
        };
        _configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configData!)
            .Build();

        // Setup HttpClient with mocked handler
        _httpClient = new HttpClient(_mockHttpMessageHandler.Object);

        _service = new WeatherCacheService(
            _databaseFixture.DbContext!,
            _configuration,
            _httpClient,
            _mockLogger.Object
        );
    }

    [Fact]
    public async Task GetCurrentWeatherAsync_WithCachedData_ReturnsCachedWeather()
    {
        // Arrange
        await _databaseFixture.CleanDatabaseAsync();
        var cachedWeather = WeatherTestData.CreateCachedCurrentWeather();
        _databaseFixture.DbContext!.CurrentWeather.Add(cachedWeather);
        await _databaseFixture.DbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetCurrentWeatherAsync();

        // Assert
        result.Should().NotBeNull();
        result!.City.Should().Be(cachedWeather.City);
        result.Temperature.Should().Be(cachedWeather.Temperature);
        result.Humidity.Should().Be(cachedWeather.Humidity);
    }

    [Fact]
    public async Task GetCurrentWeatherAsync_WithStaleData_RefreshesAndReturnsNewData()
    {
        // Arrange
        await _databaseFixture.CleanDatabaseAsync();

        // Add stale cached weather (older than refresh interval)
        var staleWeather = WeatherTestData.CreateCachedCurrentWeather();
        staleWeather.CachedAt = DateTime.UtcNow.AddHours(-2); // Older than 60 minutes
        _databaseFixture.DbContext!.CurrentWeather.Add(staleWeather);
        await _databaseFixture.DbContext.SaveChangesAsync();

        // Mock HTTP response for refresh
        var responseContent = WeatherTestData.CreateOpenWeatherMapCurrentResponse("Dresden", 25.0);
        SetupHttpResponse(HttpStatusCode.OK, responseContent);

        // Act
        var result = await _service.GetCurrentWeatherAsync();

        // Assert
        result.Should().NotBeNull();
        result!.Temperature.Should().Be(25.0); // New temperature from API

        // Verify HTTP call was made
        _mockHttpMessageHandler.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.IsAny<HttpRequestMessage>(),
            ItExpr.IsAny<CancellationToken>()
        );
    }

    [Fact]
    public async Task GetCurrentWeatherAsync_WithNoData_FetchesFromApiAndCaches()
    {
        // Arrange
        await _databaseFixture.CleanDatabaseAsync();

        // Mock HTTP response
        var responseContent = WeatherTestData.CreateOpenWeatherMapCurrentResponse();
        SetupHttpResponse(HttpStatusCode.OK, responseContent);

        // Act
        var result = await _service.GetCurrentWeatherAsync();

        // Assert
        result.Should().NotBeNull();
        result!.City.Should().Be("Dresden");
        result.Temperature.Should().Be(22.5);

        // Verify data was cached in database
        var cachedData = await _databaseFixture.DbContext!.CurrentWeather.FirstOrDefaultAsync();
        cachedData.Should().NotBeNull();
        cachedData!.Temperature.Should().Be(22.5);
    }

    [Fact]
    public async Task GetWeatherForecastAsync_WithCachedData_ReturnsCachedForecast()
    {
        // Arrange
        await _databaseFixture.CleanDatabaseAsync();
        var cachedForecast = WeatherTestData.CreateCachedWeatherForecast();
        _databaseFixture.DbContext!.WeatherForecasts.Add(cachedForecast);
        await _databaseFixture.DbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetWeatherForecastAsync();

        // Assert
        result.Should().NotBeNull();
        result!.City.Should().Be(cachedForecast.City);
        result.Forecast.Should().HaveCount(cachedForecast.Forecast.Count);
    }

    [Fact]
    public async Task GetWeatherForecastAsync_WithStaleData_RefreshesData()
    {
        // Arrange
        await _databaseFixture.CleanDatabaseAsync();

        // Add stale forecast data
        var staleForecast = WeatherTestData.CreateCachedWeatherForecast();
        staleForecast.CachedAt = DateTime.UtcNow.AddHours(-2);
        _databaseFixture.DbContext!.WeatherForecasts.Add(staleForecast);
        await _databaseFixture.DbContext.SaveChangesAsync();

        // Mock HTTP response
        var responseContent = WeatherTestData.CreateOpenWeatherMapForecastResponse("Dresden", 3);
        SetupHttpResponse(HttpStatusCode.OK, responseContent);

        // Act
        var result = await _service.GetWeatherForecastAsync();

        // Assert
        result.Should().NotBeNull();
        result!.Forecast.Should().HaveCount(3); // New forecast count

        // Verify HTTP call was made
        _mockHttpMessageHandler.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.IsAny<HttpRequestMessage>(),
            ItExpr.IsAny<CancellationToken>()
        );
    }

    [Theory]
    [InlineData(5)]
    [InlineData(10)]
    [InlineData(24)]
    public async Task GetNextHourlyForecastAsync_WithValidHours_ReturnsCorrectCount(int hours)
    {
        // Arrange
        await _databaseFixture.CleanDatabaseAsync();
        var cachedForecast = WeatherTestData.CreateCachedWeatherForecast("Dresden", 30); // More than requested
        _databaseFixture.DbContext!.WeatherForecasts.Add(cachedForecast);
        await _databaseFixture.DbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetNextHourlyForecastAsync(hours);

        // Assert
        result.Should().HaveCount(hours);
    }

    [Fact]
    public async Task IsDataStaleAsync_WithFreshData_ReturnsFalse()
    {
        // Arrange
        await _databaseFixture.CleanDatabaseAsync();
        var freshWeather = WeatherTestData.CreateCachedCurrentWeather();
        var freshForecast = WeatherTestData.CreateCachedWeatherForecast();
        freshWeather.CachedAt = DateTime.UtcNow.AddMinutes(-30); // Fresh data
        freshForecast.CachedAt = DateTime.UtcNow.AddMinutes(-30);

        _databaseFixture.DbContext!.CurrentWeather.Add(freshWeather);
        _databaseFixture.DbContext.WeatherForecasts.Add(freshForecast);
        await _databaseFixture.DbContext.SaveChangesAsync();

        // Act
        var result = await _service.IsDataStaleAsync();

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task IsDataStaleAsync_WithStaleData_ReturnsTrue()
    {
        // Arrange
        await _databaseFixture.CleanDatabaseAsync();
        var staleWeather = WeatherTestData.CreateCachedCurrentWeather();
        staleWeather.CachedAt = DateTime.UtcNow.AddHours(-2); // Stale data

        _databaseFixture.DbContext!.CurrentWeather.Add(staleWeather);
        await _databaseFixture.DbContext.SaveChangesAsync();

        // Act
        var result = await _service.IsDataStaleAsync();

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task IsDataStaleAsync_WithNoData_ReturnsTrue()
    {
        // Arrange
        await _databaseFixture.CleanDatabaseAsync();

        // Act
        var result = await _service.IsDataStaleAsync();

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task RefreshWeatherDataAsync_WithSuccessfulApiCalls_UpdatesBothCurrentAndForecast()
    {
        // Arrange
        await _databaseFixture.CleanDatabaseAsync();

        var currentWeatherResponse = WeatherTestData.CreateOpenWeatherMapCurrentResponse("Dresden", 24.0);
        var forecastResponse = WeatherTestData.CreateOpenWeatherMapForecastResponse();

        // Setup multiple HTTP responses
        _mockHttpMessageHandler.Protected()
            .SetupSequence<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(currentWeatherResponse, Encoding.UTF8, "application/json")
            })
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(forecastResponse, Encoding.UTF8, "application/json")
            });

        // Act
        await _service.RefreshWeatherDataAsync();

        // Assert
        var currentWeather = await _databaseFixture.DbContext!.CurrentWeather.FirstOrDefaultAsync();
        var forecast = await _databaseFixture.DbContext.WeatherForecasts.Include(f => f.Forecast).FirstOrDefaultAsync();

        currentWeather.Should().NotBeNull();
        currentWeather!.Temperature.Should().Be(24.0);

        forecast.Should().NotBeNull();
        forecast!.Forecast.Should().HaveCount(5);
    }

    private void SetupHttpResponse(HttpStatusCode statusCode, string content)
    {
        _mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = statusCode,
                Content = new StringContent(content, Encoding.UTF8, "application/json")
            });
    }
}