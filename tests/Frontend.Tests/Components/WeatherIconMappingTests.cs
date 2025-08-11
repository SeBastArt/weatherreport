using System.Reflection;
using Frontend.Components;
using Frontend.Models;
using Frontend.Services;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TestContext = Bunit.TestContext;

namespace Frontend.Tests.Components;

[TestClass]
public class WeatherIconMappingTests : TestContext
{
    [TestInitialize]
    public void Setup()
    {
        // Setup any required services for Blazor testing
        Services.AddSingleton<IWeatherService>(sp =>
        {
            var mock = new Mock<IWeatherService>();

            // Setup mock to return non-null values to prevent component initialization issues
            mock.Setup(x => x.GetCurrentWeatherAsync())
                .ReturnsAsync(new CurrentWeatherDto
                {
                    Temperature = 20.0,
                    Humidity = 50,
                    Description = "Clear",
                    Icon = "01d",
                    City = "Test City"
                });

            mock.Setup(x => x.GetWeatherForecastAsync())
                .ReturnsAsync(new WeatherForecastDto
                {
                    City = "Test City",
                    Forecast = new List<WeatherForecastEntryDto>()
                });

            mock.Setup(x => x.GetHourlyForecastAsync(It.IsAny<int>()))
                .ReturnsAsync(new List<WeatherForecastEntryDto>());

            mock.Setup(x => x.GetCurrentTemperatureAsync(It.IsAny<string>()))
                .ReturnsAsync(20.0);

            mock.Setup(x => x.GetTemperaturesOfTodayAsync(It.IsAny<string>()))
                .ReturnsAsync(new List<double> { 18.0, 19.0, 20.0, 21.0 });

            return mock.Object;
        });

        // Setup JSInterop mocks to handle component JavaScript calls
        JSInterop.SetupVoid("setupEscapeKeyListener", _ => true);
        JSInterop.SetupVoid("blazorInitializeIcons", _ => true);
        JSInterop.SetupVoid("drawRechartsStyleChart", _ => true);
    }

    [TestMethod]
    public void GetWeatherIconName_ClearSkyDay_ReturnsSun()
    {
        // Arrange & Act
        var result = CallGetWeatherIconName("01d");

        // Assert
        Assert.AreEqual("sun", result);
    }

    [TestMethod]
    public void GetWeatherIconName_ClearSkyNight_ReturnsMoon()
    {
        // Arrange & Act
        var result = CallGetWeatherIconName("01n");

        // Assert
        Assert.AreEqual("moon", result);
    }

    [TestMethod]
    public void GetWeatherIconName_FewCloudsDay_ReturnsCloudSun()
    {
        // Arrange & Act
        var result = CallGetWeatherIconName("02d");

        // Assert
        Assert.AreEqual("cloud-sun", result);
    }

    [TestMethod]
    public void GetWeatherIconName_FewCloudsNight_ReturnsCloudMoon()
    {
        // Arrange & Act
        var result = CallGetWeatherIconName("02n");

        // Assert
        Assert.AreEqual("cloud-moon", result);
    }

    [TestMethod]
    public void GetWeatherIconName_ScatteredCloudsDay_ReturnsCloudy()
    {
        // Arrange & Act
        var result = CallGetWeatherIconName("03d");

        // Assert
        Assert.AreEqual("cloudy", result);
    }

    [TestMethod]
    public void GetWeatherIconName_ScatteredCloudsNight_ReturnsCloudy()
    {
        // Arrange & Act
        var result = CallGetWeatherIconName("03n");

        // Assert
        Assert.AreEqual("cloudy", result);
    }

    [TestMethod]
    public void GetWeatherIconName_BrokenCloudsDay_ReturnsCloud()
    {
        // Arrange & Act
        var result = CallGetWeatherIconName("04d");

        // Assert
        Assert.AreEqual("cloud", result);
    }

    [TestMethod]
    public void GetWeatherIconName_BrokenCloudsNight_ReturnsCloud()
    {
        // Arrange & Act
        var result = CallGetWeatherIconName("04n");

        // Assert
        Assert.AreEqual("cloud", result);
    }

    [TestMethod]
    public void GetWeatherIconName_ShowerRainDay_ReturnsCloudDrizzle()
    {
        // Arrange & Act
        var result = CallGetWeatherIconName("09d");

        // Assert
        Assert.AreEqual("cloud-drizzle", result);
    }

    [TestMethod]
    public void GetWeatherIconName_ShowerRainNight_ReturnsCloudDrizzle()
    {
        // Arrange & Act
        var result = CallGetWeatherIconName("09n");

        // Assert
        Assert.AreEqual("cloud-drizzle", result);
    }

    [TestMethod]
    public void GetWeatherIconName_RainDay_ReturnsCloudRain()
    {
        // Arrange & Act
        var result = CallGetWeatherIconName("10d");

        // Assert
        Assert.AreEqual("cloud-rain", result);
    }

    [TestMethod]
    public void GetWeatherIconName_RainNight_ReturnsCloudMoonRain()
    {
        // Arrange & Act
        var result = CallGetWeatherIconName("10n");

        // Assert
        Assert.AreEqual("cloud-moon-rain", result);
    }

    [TestMethod]
    public void GetWeatherIconName_ThunderstormDay_ReturnsCloudLightning()
    {
        // Arrange & Act
        var result = CallGetWeatherIconName("11d");

        // Assert
        Assert.AreEqual("cloud-lightning", result);
    }

    [TestMethod]
    public void GetWeatherIconName_ThunderstormNight_ReturnsCloudLightning()
    {
        // Arrange & Act
        var result = CallGetWeatherIconName("11n");

        // Assert
        Assert.AreEqual("cloud-lightning", result);
    }

    [TestMethod]
    public void GetWeatherIconName_SnowDay_ReturnsCloudSnow()
    {
        // Arrange & Act
        var result = CallGetWeatherIconName("13d");

        // Assert
        Assert.AreEqual("cloud-snow", result);
    }

    [TestMethod]
    public void GetWeatherIconName_SnowNight_ReturnsCloudSnow()
    {
        // Arrange & Act
        var result = CallGetWeatherIconName("13n");

        // Assert
        Assert.AreEqual("cloud-snow", result);
    }

    [TestMethod]
    public void GetWeatherIconName_MistDay_ReturnsCloudFog()
    {
        // Arrange & Act
        var result = CallGetWeatherIconName("50d");

        // Assert
        Assert.AreEqual("cloud-fog", result);
    }

    [TestMethod]
    public void GetWeatherIconName_MistNight_ReturnsCloudFog()
    {
        // Arrange & Act
        var result = CallGetWeatherIconName("50n");

        // Assert
        Assert.AreEqual("cloud-fog", result);
    }

    [TestMethod]
    public void GetWeatherIconName_InvalidCode_ReturnsSunFallback()
    {
        // Arrange & Act
        var result = CallGetWeatherIconName("99x");

        // Assert
        Assert.AreEqual("sun", result);
    }

    [TestMethod]
    public void GetWeatherIconName_EmptyString_ReturnsSunFallback()
    {
        // Arrange & Act
        var result = CallGetWeatherIconName("");

        // Assert
        Assert.AreEqual("sun", result);
    }

    [TestMethod]
    public void GetWeatherIconName_NullString_ReturnsSunFallback()
    {
        // Arrange & Act
        var result = CallGetWeatherIconName(null);

        // Assert
        Assert.AreEqual("sun", result);
    }

    [TestMethod]
    public void GetWeatherIconName_AllCommonOpenWeatherMapCodes_ReturnValidIcons()
    {
        // Arrange
        var expectedMappings = new[]
        {
            ("01d", "sun"), ("01n", "moon"), // clear sky
            ("02d", "cloud-sun"), ("02n", "cloud-moon"), // few clouds
            ("03d", "cloudy"), ("03n", "cloudy"), // scattered clouds
            ("04d", "cloud"), ("04n", "cloud"), // broken clouds
            ("09d", "cloud-drizzle"), ("09n", "cloud-drizzle"), // shower rain
            ("10d", "cloud-rain"), ("10n", "cloud-moon-rain"), // rain
            ("11d", "cloud-lightning"), ("11n", "cloud-lightning"), // thunderstorm
            ("13d", "cloud-snow"), ("13n", "cloud-snow"), // snow
            ("50d", "cloud-fog"), ("50n", "cloud-fog") // mist
        };

        // Act & Assert
        foreach (var (iconCode, expectedIcon) in expectedMappings)
        {
            var result = CallGetWeatherIconName(iconCode);
            Assert.AreEqual(expectedIcon, result,
                $"Icon code '{iconCode}' should map to '{expectedIcon}' but returned '{result}'");
        }
    }

    [TestMethod]
    public void GetWeatherIconName_RealBackendIconCodes_ReturnCorrectIcons()
    {
        // Test with actual icon codes from backend API response
        var backendIconCodes = new[] { "01d", "01n", "04d", "04n" };

        foreach (var iconCode in backendIconCodes)
        {
            var result = CallGetWeatherIconName(iconCode);

            // Ensure it's not falling back to sun for valid codes (except 01d which is sun)
            Assert.IsNotNull(result);
            Assert.IsFalse(string.IsNullOrWhiteSpace(result));

            if (iconCode != "01d")
                Assert.AreNotEqual("sun", result, $"Icon code '{iconCode}' should not fallback to sun");
        }
    }

    /// <summary>
    ///     Helper method to test the private GetWeatherIconName method through component rendering
    /// </summary>
    private string CallGetWeatherIconName(string? iconCode)
    {
        // Since GetWeatherIconName is private, we need to access it through component testing
        // We'll create a simple test component that exposes this functionality

        // Create a test component instance
        var component = RenderComponent<WeatherDashboard>();

        // Use reflection to access the private method
        var method = typeof(WeatherDashboard).GetMethod("GetWeatherIconName",
            BindingFlags.NonPublic | BindingFlags.Instance);

        if (method == null)
            throw new InvalidOperationException("GetWeatherIconName method not found");

        // Call the method with the test icon code
        var result = method.Invoke(component.Instance, new object?[] { iconCode });

        return result?.ToString() ?? string.Empty;
    }
}