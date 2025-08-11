using BackendApi.Data;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;
using Xunit;

namespace BackendApi.Tests.Fixtures;

/// <summary>
///     Test fixture for database integration tests using Testcontainers
/// </summary>
public class DatabaseFixture : IAsyncLifetime
{
    public PostgreSqlContainer? _postgresContainer;
    public WeatherCacheDbContext? DbContext { get; private set; }

    public async Task InitializeAsync()
    {
        // Start PostgreSQL container
        _postgresContainer = new PostgreSqlBuilder()
            .WithImage("postgres:15")
            .WithDatabase("weathercache_test")
            .WithUsername("testuser")
            .WithPassword("testpass")
            .WithCleanUp(true)
            .Build();

        await _postgresContainer.StartAsync();

        // Setup DbContext with container connection string
        var options = new DbContextOptionsBuilder<WeatherCacheDbContext>()
            .UseNpgsql(_postgresContainer.GetConnectionString())
            .Options;

        DbContext = new WeatherCacheDbContext(options);

        // Ensure database is created and migrated
        await DbContext.Database.EnsureCreatedAsync();
    }

    public async Task DisposeAsync()
    {
        if (DbContext != null) await DbContext.DisposeAsync();

        if (_postgresContainer != null)
        {
            await _postgresContainer.StopAsync();
            await _postgresContainer.DisposeAsync();
        }
    }

    /// <summary>
    ///     Clean database between tests
    /// </summary>
    public async Task CleanDatabaseAsync()
    {
        if (DbContext == null) return;

        await DbContext.WeatherForecasts.ExecuteDeleteAsync();
        await DbContext.CurrentWeather.ExecuteDeleteAsync();
        await DbContext.SaveChangesAsync();
    }
}