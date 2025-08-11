using Application.Interfaces;
using BackendApi.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BackendApi.Tests.Fixtures;

/// <summary>
///     Custom WebApplicationFactory for integration tests
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _connectionString;

    public CustomWebApplicationFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove the existing DbContext registration
            services.RemoveAll(typeof(DbContextOptions<WeatherCacheDbContext>));
            services.RemoveAll(typeof(WeatherCacheDbContext));

            // Replace InfluxDB service with mock to avoid connection issues
            services.RemoveAll(typeof(IInfluxDbService));
            var mockInfluxDbService = new Mock<IInfluxDbService>();

            // Setup default mock behavior - return null for no data (new nullable pattern)
            mockInfluxDbService.Setup(x => x.GetTemperature(It.IsAny<string>()))
                .ReturnsAsync((double?)null);
            mockInfluxDbService.Setup(x => x.GetBattery(It.IsAny<string>()))
                .ReturnsAsync((double?)null);
            mockInfluxDbService.Setup(x => x.GetHumidity(It.IsAny<string>()))
                .ReturnsAsync((double?)null);
            mockInfluxDbService.Setup(x => x.GetTemperaturesOfToday(It.IsAny<string>()))
                .ReturnsAsync(new List<double>());
            mockInfluxDbService.Setup(x => x.GetHumidityOfToday(It.IsAny<string>()))
                .ReturnsAsync(new List<double>());

            services.AddSingleton(mockInfluxDbService.Object);

            // Add test database
            services.AddDbContext<WeatherCacheDbContext>(options => { options.UseNpgsql(_connectionString); });

            // Suppress logging during tests
            services.AddLogging(builder => builder.SetMinimumLevel(LogLevel.Critical));
        });

        builder.UseEnvironment("Testing");

        // Configure to skip automatic migrations during testing
        builder.ConfigureServices(services =>
        {
            // Add a marker to identify this is a test environment
            services.AddSingleton<TestEnvironmentMarker>();
        });
    }
}

/// <summary>
///     Marker class to identify test environment
/// </summary>
public class TestEnvironmentMarker
{
}