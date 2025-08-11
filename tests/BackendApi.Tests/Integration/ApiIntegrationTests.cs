using System.Net;
using System.Net.Http.Json;
using BackendApi.Models;
using BackendApi.Tests.Fixtures;
using BackendApi.Tests.TestData;
using FluentAssertions;
using Xunit;

namespace BackendApi.Tests.Integration;

[Collection("Database")]
public class ApiIntegrationTests : IClassFixture<DatabaseFixture>, IDisposable
{
    private readonly HttpClient _client;
    private readonly DatabaseFixture _databaseFixture;
    private readonly CustomWebApplicationFactory _factory;

    public ApiIntegrationTests(DatabaseFixture databaseFixture)
    {
        _databaseFixture = databaseFixture;
        _factory = new CustomWebApplicationFactory(_databaseFixture._postgresContainer?.GetConnectionString() ??
                                                   "Host=localhost;Database=weathercache_test;Username=testuser;Password=testpass");
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task GetCurrentWeather_WithCachedData_ReturnsOkWithWeatherData()
    {
        // Arrange
        await _databaseFixture.CleanDatabaseAsync();
        var cachedWeather = WeatherTestData.CreateCachedCurrentWeather("Berlin", 25.0);
        _databaseFixture.DbContext!.CurrentWeather.Add(cachedWeather);
        await _databaseFixture.DbContext.SaveChangesAsync();

        // Act
        var response = await _client.GetAsync("/api/ThingsNetwork/GetCurrentWeather");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var weather = await response.Content.ReadFromJsonAsync<CurrentWeatherDto>();
        weather.Should().NotBeNull();
        weather!.City.Should().Be("Berlin");
        weather.Temperature.Should().Be(25.0);
    }

    [Fact]
    public async Task GetCurrentWeather_WithNoData_ReturnsNotFound()
    {
        // Arrange
        await _databaseFixture.CleanDatabaseAsync();

        // Act
        var response = await _client.GetAsync("/api/ThingsNetwork/GetCurrentWeather");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetWeatherForecast_WithCachedData_ReturnsOkWithForecastData()
    {
        // Arrange
        await _databaseFixture.CleanDatabaseAsync();
        var cachedForecast = WeatherTestData.CreateCachedWeatherForecast("Hamburg", 7);
        _databaseFixture.DbContext!.WeatherForecasts.Add(cachedForecast);
        await _databaseFixture.DbContext.SaveChangesAsync();

        // Act
        var response = await _client.GetAsync("/api/ThingsNetwork/GetWeatherForecast");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var forecast = await response.Content.ReadFromJsonAsync<WeatherForecastDto>();
        forecast.Should().NotBeNull();
        forecast!.City.Should().Be("Hamburg");
        forecast.Forecast.Should().HaveCount(7);
    }

    [Theory]
    [InlineData("0004A30B001FB02B")]
    [InlineData("A84041000181854C")]
    [InlineData("")]
    [InlineData(null)]
    public async Task GetTemperature_WithVariousEuis_ReturnsAppropriateResponse(string? eui)
    {
        // Act
        string url;
        if (eui == null)
            url = "/api/ThingsNetwork/GetTemperature"; // No query parameter at all
        else
            url = $"/api/ThingsNetwork/GetTemperature?eui={Uri.EscapeDataString(eui)}"; // Properly escape parameter
        var response = await _client.GetAsync(url);

        // Assert
        if (string.IsNullOrEmpty(eui))
            // When eui parameter is null or empty, controller returns NoContent (due to default parameter)
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        else
            // With mocked InfluxDB service returning null, controller returns NotFound
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetNextHourlyForecast_WithDefaultHours_ReturnsOkResponse()
    {
        // Arrange
        await _databaseFixture.CleanDatabaseAsync();
        var cachedForecast = WeatherTestData.CreateCachedWeatherForecast("Dresden", 20);
        _databaseFixture.DbContext!.WeatherForecasts.Add(cachedForecast);
        await _databaseFixture.DbContext.SaveChangesAsync();

        // Act
        var response = await _client.GetAsync("/api/ThingsNetwork/GetNextHourlyForecast");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var forecast = await response.Content.ReadFromJsonAsync<List<WeatherForecastEntryDto>>();
        forecast.Should().NotBeNull();
        forecast.Should().HaveCount(15); // Default hours parameter
    }

    [Theory]
    [InlineData(5)]
    [InlineData(10)]
    [InlineData(24)]
    public async Task GetNextHourlyForecast_WithSpecifiedHours_ReturnsCorrectCount(int hours)
    {
        // Arrange
        await _databaseFixture.CleanDatabaseAsync();
        var cachedForecast = WeatherTestData.CreateCachedWeatherForecast("Munich", 30);
        _databaseFixture.DbContext!.WeatherForecasts.Add(cachedForecast);
        await _databaseFixture.DbContext.SaveChangesAsync();

        // Act
        var response = await _client.GetAsync($"/api/ThingsNetwork/GetNextHourlyForecast?hours={hours}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var forecast = await response.Content.ReadFromJsonAsync<List<WeatherForecastEntryDto>>();
        forecast.Should().NotBeNull();
        forecast.Should().HaveCount(Math.Min(hours, 30)); // Limited by available cached data
    }

    [Fact]
    public async Task GetNext5HourlyForecast_ReturnsExactly5Entries()
    {
        // Arrange
        await _databaseFixture.CleanDatabaseAsync();
        var cachedForecast = WeatherTestData.CreateCachedWeatherForecast("Cologne", 10);
        _databaseFixture.DbContext!.WeatherForecasts.Add(cachedForecast);
        await _databaseFixture.DbContext.SaveChangesAsync();

        // Act
        var response = await _client.GetAsync("/api/ThingsNetwork/GetNext5HourlyForecast");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var forecast = await response.Content.ReadFromJsonAsync<List<WeatherForecastEntryDto>>();
        forecast.Should().NotBeNull();
        forecast.Should().HaveCount(5);
    }

    [Fact]
    public async Task Api_SupportsAllHttpMethods()
    {
        // This test verifies that the API correctly handles different HTTP methods
        // and returns appropriate status codes

        // Test GET endpoints (should work)
        var getResponse = await _client.GetAsync("/api/ThingsNetwork/GetCurrentWeather");
        getResponse.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.NotFound);

        // Test POST on GET endpoint (should not be allowed)
        var postResponse = await _client.PostAsync("/api/ThingsNetwork/GetCurrentWeather", null);
        postResponse.StatusCode.Should().Be(HttpStatusCode.MethodNotAllowed);

        // Test PUT on GET endpoint (should not be allowed)
        var putResponse = await _client.PutAsync("/api/ThingsNetwork/GetCurrentWeather", null);
        putResponse.StatusCode.Should().Be(HttpStatusCode.MethodNotAllowed);

        // Test DELETE on GET endpoint (should not be allowed)
        var deleteResponse = await _client.DeleteAsync("/api/ThingsNetwork/GetCurrentWeather");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.MethodNotAllowed);
    }

    [Fact]
    public async Task Api_ReturnsCorrectContentType()
    {
        // Arrange
        await _databaseFixture.CleanDatabaseAsync();
        var cachedWeather = WeatherTestData.CreateCachedCurrentWeather();
        _databaseFixture.DbContext!.CurrentWeather.Add(cachedWeather);
        await _databaseFixture.DbContext.SaveChangesAsync();

        // Act
        var response = await _client.GetAsync("/api/ThingsNetwork/GetCurrentWeather");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/json");
    }

    private void Dispose(bool disposing)
    {
        if (disposing)
        {
            _client?.Dispose();
            _factory?.Dispose();
        }
    }
}