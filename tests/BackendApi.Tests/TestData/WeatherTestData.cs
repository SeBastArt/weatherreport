using System.Globalization;
using BackendApi.Models;
using BackendApi.Models.WeatherCache;

namespace BackendApi.Tests.TestData;

/// <summary>
///     Factory class for creating test data objects
/// </summary>
public static class WeatherTestData
{
    public static CurrentWeatherDto CreateCurrentWeatherDto(string city = "Dresden", double temperature = 22.5)
    {
        return new CurrentWeatherDto
        {
            City = city,
            Temperature = temperature,
            Humidity = 65,
            Pressure = 1013,
            Description = "Clear sky",
            Icon = "01d",
            WindSpeed = 3.2,
            WindDegree = 180,
            DateTime = DateTime.UtcNow
        };
    }

    public static WeatherForecastDto CreateWeatherForecastDto(string city = "Dresden", int entryCount = 5)
    {
        var entries = new List<WeatherForecastEntryDto>();
        var baseTime = DateTime.UtcNow;

        for (var i = 0; i < entryCount; i++)
            entries.Add(new WeatherForecastEntryDto
            {
                DateTime = baseTime.AddHours(i * 3),
                Temperature = 20 + i * 2,
                Humidity = 60 + i,
                Pressure = 1010 + i,
                Description = $"Weather {i}",
                Icon = "01d",
                WindSpeed = 2.0 + i,
                WindDegree = 180 + i * 10
            });

        return new WeatherForecastDto
        {
            City = city,
            Forecast = entries
        };
    }

    public static CachedCurrentWeather CreateCachedCurrentWeather(string city = "Dresden", double temperature = 22.5)
    {
        return new CachedCurrentWeather
        {
            City = city,
            Temperature = temperature,
            Humidity = 65,
            Pressure = 1013,
            Description = "Clear sky",
            Icon = "01d",
            WindSpeed = 3.2,
            WindDegree = 180,
            WeatherDateTime = DateTime.UtcNow,
            CachedAt = DateTime.UtcNow
        };
    }

    public static CachedWeatherForecast CreateCachedWeatherForecast(string city = "Dresden", int entryCount = 5)
    {
        var forecast = new CachedWeatherForecast
        {
            City = city,
            CachedAt = DateTime.UtcNow,
            Forecast = new List<CachedWeatherForecastEntry>()
        };

        var baseTime = DateTime.UtcNow;
        for (var i = 0; i < entryCount; i++)
            forecast.Forecast.Add(new CachedWeatherForecastEntry
            {
                DateTime = baseTime.AddHours(i * 3),
                Temperature = 20 + i * 2,
                Humidity = 60 + i,
                Pressure = 1010 + i,
                Description = $"Weather {i}",
                Icon = "01d",
                WindSpeed = 2.0 + i,
                WindDegree = 180 + i * 10,
                Forecast = forecast
            });

        return forecast;
    }

    public static List<double> CreateTemperatureList(int count = 24)
    {
        var temperatures = new List<double>();
        var random = new Random(42); // Fixed seed for reproducible tests

        for (var i = 0; i < count; i++) temperatures.Add(20.0 + random.NextDouble() * 10); // 20-30°C

        return temperatures;
    }

    public static string CreateOpenWeatherMapCurrentResponse(string city = "Dresden", double temperature = 22.5)
    {
        return $@"{{
            ""weather"": [{{
                ""main"": ""Clear"",
                ""description"": ""clear sky"",
                ""icon"": ""01d""
            }}],
            ""main"": {{
                ""temp"": {temperature.ToString(CultureInfo.InvariantCulture)},
                ""humidity"": 65,
                ""pressure"": 1013
            }},
            ""wind"": {{
                ""speed"": {3.2.ToString(CultureInfo.InvariantCulture)},
                ""deg"": 180
            }},
            ""dt"": {DateTimeOffset.UtcNow.ToUnixTimeSeconds()},
            ""name"": ""{city}""
        }}";
    }

    public static string CreateOpenWeatherMapForecastResponse(string city = "Dresden", int entryCount = 5)
    {
        var entries = new List<string>();
        var baseTime = DateTimeOffset.UtcNow;

        for (var i = 0; i < entryCount; i++)
        {
            var time = baseTime.AddHours(i * 3);
            entries.Add($@"{{
                ""dt_txt"": ""{time:yyyy-MM-dd HH:mm:ss}"",
                ""main"": {{
                    ""temp"": {(20 + i * 2).ToString(CultureInfo.InvariantCulture)},
                    ""humidity"": {60 + i},
                    ""pressure"": {1010 + i}
                }},
                ""weather"": [{{
                    ""main"": ""Clear"",
                    ""description"": ""weather {i}"",
                    ""icon"": ""01d""
                }}],
                ""wind"": {{
                    ""speed"": {(2.0 + i).ToString(CultureInfo.InvariantCulture)},
                    ""deg"": {180 + i * 10}
                }}
            }}");
        }

        return $@"{{
            ""city"": {{
                ""name"": ""{city}""
            }},
            ""list"": [{string.Join(",", entries)}]
        }}";
    }
}