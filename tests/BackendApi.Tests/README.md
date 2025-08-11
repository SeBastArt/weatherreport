# BackendApi Unit Tests

This project contains comprehensive unit and integration tests for the BackendApi project following .NET testing best
practices.

## Framework Stack

- **xUnit** - Modern testing framework with excellent .NET integration
- **FluentAssertions** - More readable and expressive assertions
- **Moq** - Powerful mocking framework for dependencies
- **Testcontainers** - Real PostgreSQL database for integration tests
- **Microsoft.AspNetCore.Mvc.Testing** - ASP.NET Core integration testing

## Test Structure

```
BackendApi.Tests/
├── Controllers/           # Controller unit tests
│   └── ThingsNetworkControllerTests.cs
├── Services/             # Service layer tests
│   ├── WeatherCacheServiceTests.cs
│   └── WeatherCacheBackgroundServiceTests.cs
├── Integration/          # End-to-end API tests
│   └── ApiIntegrationTests.cs
├── Models/              # Model and DTO tests
│   └── WeatherModelTests.cs
├── Fixtures/            # Test infrastructure
│   ├── DatabaseFixture.cs
│   └── WebApplicationFactory.cs
├── TestData/           # Test data factories
│   └── WeatherTestData.cs
└── TestBase.cs         # Common test functionality
```

## Test Categories

### 1. Controller Tests (`Controllers/`)

- **Unit tests** for API controllers
- **Mocked dependencies** (InfluxDbService, WeatherCacheService)
- **Input validation** and edge cases
- **HTTP response verification**

### 2. Service Tests (`Services/`)

- **WeatherCacheService**: Database integration with Testcontainers
- **WeatherCacheBackgroundService**: Background service behavior
- **HTTP client mocking** for external API calls
- **Database state verification**

### 3. Integration Tests (`Integration/`)

- **Full API testing** with real HTTP requests
- **Database integration** using Testcontainers
- **End-to-end workflows**
- **HTTP method validation**

### 4. Model Tests (`Models/`)

- **DTO validation** and mapping
- **Data relationships** and constraints
- **Serialization support**

## Running Tests

```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test category
dotnet test --filter "Category=Unit"
dotnet test --filter "Category=Integration"

# Run tests in parallel (default)
dotnet test --parallel

# Run specific test class
dotnet test --filter "ClassName~ThingsNetworkController"
```

## Key Features

### 🐳 **Testcontainers Integration**

- Real PostgreSQL database for reliable integration tests
- Automatic container lifecycle management
- Isolated test data per test run

### 🎯 **Comprehensive Mocking**

- HTTP client mocking for OpenWeatherMap API
- Service layer mocking for unit tests
- Background service testing with cancellation tokens

### 📊 **Test Data Factories**

- Reusable test data creation
- Realistic data scenarios
- Easy customization for specific test cases

### 🔧 **Testing Best Practices**

- Arrange-Act-Assert pattern
- Descriptive test names
- Theory tests for multiple scenarios
- Proper async/await usage
- Clean test isolation

## Test Configuration

### Database Tests

Tests use Testcontainers to spin up a real PostgreSQL instance:

- **Automatic setup/teardown**
- **Clean database** between tests
- **Entity Framework migrations** applied automatically

### HTTP Client Mocking

External API calls are mocked using `Moq.Protected`:

```csharp
_mockHttpMessageHandler.Protected()
    .Setup<Task<HttpResponseMessage>>("SendAsync", ...)
    .ReturnsAsync(new HttpResponseMessage { ... });
```

### Background Service Testing

Background services are tested with:

- **Cancellation token support**
- **Exception handling verification**
- **Service lifecycle testing**

## Environment Setup

Tests use `appsettings.json` with test-specific configuration:

- Test database connection strings
- Mock API keys
- Shorter refresh intervals for faster tests

## Coverage Goals

Target minimum coverage:

- **Statements**: 85%
- **Branches**: 80%
- **Methods**: 90%

## Common Patterns

### Controller Testing

```csharp
[Theory]
[InlineData("validEui")]
public async Task GetTemperature_WithValidEui_ReturnsOk(string eui)
{
    // Arrange
    _mockService.Setup(x => x.GetTemperature(eui)).ReturnsAsync(23.5);
    
    // Act
    var result = await _controller.GetTemperature(eui);
    
    // Assert
    result.Result.Should().BeOfType<OkObjectResult>();
}
```

### Service Testing with Database

```csharp
[Fact]
public async Task GetWeather_WithCachedData_ReturnsCachedData()
{
    // Arrange
    await _databaseFixture.CleanDatabaseAsync();
    var weather = WeatherTestData.CreateCachedWeather();
    _dbContext.Add(weather);
    await _dbContext.SaveChangesAsync();
    
    // Act
    var result = await _service.GetCurrentWeatherAsync();
    
    // Assert
    result.Should().NotBeNull();
    result!.Temperature.Should().Be(weather.Temperature);
}
```

### Integration Testing

```csharp
[Fact]
public async Task GetWeather_ReturnsValidResponse()
{
    // Act
    var response = await _client.GetAsync("/api/ThingsNetwork/GetCurrentWeather");
    
    // Assert
    response.StatusCode.Should().Be(HttpStatusCode.OK);
    var weather = await response.Content.ReadFromJsonAsync<CurrentWeatherDto>();
    weather.Should().NotBeNull();
}
```

## Troubleshooting

### Common Issues

1. **Testcontainers not starting**: Ensure Docker is running
2. **Database connection issues**: Check PostgreSQL container status
3. **HTTP client mocking**: Verify mock setup matches actual requests
4. **Background service tests timing out**: Adjust cancellation token timeouts

### Debug Tips

- Use `dotnet test --logger console` for detailed output
- Check container logs: `docker logs <container_id>`
- Use debugger breakpoints in test methods
- Verify mock setups with `.Verify()` calls

This testing framework provides comprehensive coverage of the BackendApi functionality while following modern .NET
testing best practices.