using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace BackendApi.Tests;

/// <summary>
///     Base class for all tests providing common setup and utilities
/// </summary>
public abstract class TestBase : IDisposable
{
    protected readonly IConfiguration Configuration;
    protected readonly Mock<ILogger> MockLogger;
    protected readonly IServiceCollection Services;

    protected TestBase()
    {
        // Setup configuration
        Configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

        Services = new ServiceCollection();
        MockLogger = new Mock<ILogger>();

        SetupServices();
    }

    public virtual void Dispose()
    {
        // Cleanup resources
    }

    protected virtual void SetupServices()
    {
        Services.AddSingleton(Configuration);
        Services.AddLogging();
    }

    protected ServiceProvider BuildServiceProvider()
    {
        return Services.BuildServiceProvider();
    }

    protected Mock<T> CreateMock<T>() where T : class
    {
        return new Mock<T>();
    }
}