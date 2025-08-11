using System.Text.Json;
using Frontend.Models;

namespace Frontend.Services;

public interface IWeatherService
{
    Task<CurrentWeatherDto?> GetCurrentWeatherAsync();
    Task<WeatherForecastDto?> GetWeatherForecastAsync();
    Task<List<WeatherForecastEntryDto>> GetHourlyForecastAsync(int hours = 15);
    Task<double?> GetCurrentTemperatureAsync(string eui);
    Task<List<double>> GetTemperaturesOfTodayAsync(string eui);
}

public class WeatherService : IWeatherService
{
    private readonly string _baseUrl;
    private readonly HttpClient _httpClient;

    public WeatherService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;

        // Try multiple configuration keys - NO FALLBACK!
        _baseUrl = configuration["BackendApi:BaseUrl"]
                   ?? configuration["BackendApi:Url"]
                   ?? throw new InvalidOperationException(
                       "Backend API URL not configured! Set BackendApi:BaseUrl or BackendApi:Url");

        // Debug logging to see which URL is being used
        Console.WriteLine($"WeatherService initialized with base URL: {_baseUrl}");
    }

    public async Task<CurrentWeatherDto?> GetCurrentWeatherAsync()
    {
        var response = await _httpClient.GetAsync($"{_baseUrl}/api/ThingsNetwork/GetCurrentWeather");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<CurrentWeatherDto>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
    }

    public async Task<WeatherForecastDto?> GetWeatherForecastAsync()
    {
        var response = await _httpClient.GetAsync($"{_baseUrl}/api/ThingsNetwork/GetWeatherForecast");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<WeatherForecastDto>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
    }

    public async Task<List<WeatherForecastEntryDto>> GetHourlyForecastAsync(int hours = 15)
    {
        var response = await _httpClient.GetAsync($"{_baseUrl}/api/ThingsNetwork/GetNextHourlyForecast?hours={hours}");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<WeatherForecastEntryDto>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        })!;
    }

    public async Task<double?> GetCurrentTemperatureAsync(string eui)
    {
        var response = await _httpClient.GetAsync($"{_baseUrl}/api/ThingsNetwork/GetTemperature?eui={eui}");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<double>(json);
    }

    public async Task<List<double>> GetTemperaturesOfTodayAsync(string eui)
    {
        var response = await _httpClient.GetAsync($"{_baseUrl}/api/ThingsNetwork/GetTemperaturesOfToday?eui={eui}");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<double>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        })!;
    }
}