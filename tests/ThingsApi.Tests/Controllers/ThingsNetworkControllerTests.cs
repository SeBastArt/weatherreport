using System.Text.Json;
using Application.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ThingsApi.Controllers;
using Xunit;

namespace ThingsApi.Tests.Controllers;

public class ThingsNetworkControllerTests
{
    private readonly ThingsNetworkController _controller;
    private readonly Mock<IInfluxDbService> _mockInfluxDbService;

    public ThingsNetworkControllerTests()
    {
        _mockInfluxDbService = new Mock<IInfluxDbService>();
        _controller = new ThingsNetworkController(_mockInfluxDbService.Object);
    }

    [Fact]
    public void Constructor_WithValidInfluxDbService_ShouldInitializeController()
    {
        // Arrange & Act
        var controller = new ThingsNetworkController(_mockInfluxDbService.Object);

        // Assert
        controller.Should().NotBeNull();
    }

    [Fact]
    public void Constructor_WithNullInfluxDbService_ShouldNotThrow()
    {
        // Act & Assert
        var act = () => new ThingsNetworkController(null!);
        act.Should().NotThrow();

        // The controller can be created with null service (though it will fail at runtime when used)
        var controller = new ThingsNetworkController(null!);
        controller.Should().NotBeNull();
    }

    [Fact]
    public void PostDataPoint_WithValidData_ReturnsOkResult()
    {
        // Arrange
        var testData = new { temperature = 23.5, humidity = 65 };
        var jsonElement = JsonSerializer.SerializeToElement(testData);

        _mockInfluxDbService.Setup(x => x.PostDataPoint(It.IsAny<JsonElement>()))
            .Verifiable();

        // Act
        var result = _controller.PostDataPoint(jsonElement);

        // Assert
        result.Should().BeOfType<OkResult>();
        _mockInfluxDbService.Verify(x => x.PostDataPoint(jsonElement), Times.Once);
    }

    [Fact]
    public void PostDataPoint_WithComplexPayload_CallsServiceAndReturnsOk()
    {
        // Arrange
        var complexPayload = new
        {
            end_device_ids = new
            {
                device_id = "dragino-sensor-1",
                dev_eui = "1234567890ABCDEF",
                application_ids = new { application_id = "weather-station" }
            },
            uplink_message = new
            {
                decoded_payload = new
                {
                    Temperature = 22.5,
                    Battery = 3.7
                },
                received_at = "2023-10-01T12:00:00Z"
            }
        };
        var jsonElement = JsonSerializer.SerializeToElement(complexPayload);

        _mockInfluxDbService.Setup(x => x.PostDataPoint(It.IsAny<JsonElement>()))
            .Verifiable();

        // Act
        var result = _controller.PostDataPoint(jsonElement);

        // Assert
        result.Should().BeOfType<OkResult>();
        _mockInfluxDbService.Verify(x => x.PostDataPoint(jsonElement), Times.Once);
    }

    [Fact]
    public void PostDataPoint_WithEmptyJsonElement_CallsServiceAndReturnsOk()
    {
        // Arrange
        var emptyData = new { };
        var jsonElement = JsonSerializer.SerializeToElement(emptyData);

        _mockInfluxDbService.Setup(x => x.PostDataPoint(It.IsAny<JsonElement>()))
            .Verifiable();

        // Act
        var result = _controller.PostDataPoint(jsonElement);

        // Assert
        result.Should().BeOfType<OkResult>();
        _mockInfluxDbService.Verify(x => x.PostDataPoint(jsonElement), Times.Once);
    }

    [Fact]
    public void PostDataPoint_WithStringData_CallsServiceAndReturnsOk()
    {
        // Arrange
        var stringData = "test string data";
        var jsonElement = JsonSerializer.SerializeToElement(stringData);

        _mockInfluxDbService.Setup(x => x.PostDataPoint(It.IsAny<JsonElement>()))
            .Verifiable();

        // Act
        var result = _controller.PostDataPoint(jsonElement);

        // Assert
        result.Should().BeOfType<OkResult>();
        _mockInfluxDbService.Verify(x => x.PostDataPoint(jsonElement), Times.Once);
    }

    [Fact]
    public void PostDataPoint_WithArrayData_CallsServiceAndReturnsOk()
    {
        // Arrange
        var arrayData = new[] { 1, 2, 3, 4, 5 };
        var jsonElement = JsonSerializer.SerializeToElement(arrayData);

        _mockInfluxDbService.Setup(x => x.PostDataPoint(It.IsAny<JsonElement>()))
            .Verifiable();

        // Act
        var result = _controller.PostDataPoint(jsonElement);

        // Assert
        result.Should().BeOfType<OkResult>();
        _mockInfluxDbService.Verify(x => x.PostDataPoint(jsonElement), Times.Once);
    }

    [Fact]
    public void PostDataPoint_WhenServiceThrowsException_PropagatesException()
    {
        // Arrange
        var testData = new { temperature = 23.5 };
        var jsonElement = JsonSerializer.SerializeToElement(testData);

        _mockInfluxDbService.Setup(x => x.PostDataPoint(It.IsAny<JsonElement>()))
            .Throws(new InvalidOperationException("InfluxDB connection failed"));

        // Act & Assert
        var act = () => _controller.PostDataPoint(jsonElement);
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("InfluxDB connection failed");

        _mockInfluxDbService.Verify(x => x.PostDataPoint(jsonElement), Times.Once);
    }

    [Fact]
    public void PostDataPoint_VerifyRouteAttribute_HasCorrectRoute()
    {
        // Arrange & Act
        var method = typeof(ThingsNetworkController).GetMethod(nameof(ThingsNetworkController.PostDataPoint));
        var routeAttribute = method?.GetCustomAttributes(typeof(HttpPostAttribute), false)
            .Cast<HttpPostAttribute>()
            .FirstOrDefault();

        // Assert
        routeAttribute.Should().NotBeNull();
        routeAttribute!.Template.Should().Be("PostDataPoint");
        routeAttribute.Name.Should().Be("PostDataPoint");
    }

    [Fact]
    public void Controller_VerifyRouteAttribute_HasCorrectRoute()
    {
        // Arrange & Act
        var routeAttribute = typeof(ThingsNetworkController).GetCustomAttributes(typeof(RouteAttribute), false)
            .Cast<RouteAttribute>()
            .FirstOrDefault();

        // Assert
        routeAttribute.Should().NotBeNull();
        routeAttribute!.Template.Should().Be("api/[controller]");
    }

    [Fact]
    public void Controller_VerifyApiControllerAttribute_IsPresent()
    {
        // Arrange & Act
        var apiControllerAttribute = typeof(ThingsNetworkController)
            .GetCustomAttributes(typeof(ApiControllerAttribute), false)
            .Cast<ApiControllerAttribute>()
            .FirstOrDefault();

        // Assert
        apiControllerAttribute.Should().NotBeNull();
    }

    [Fact]
    public void PostDataPoint_WithRealDraginoPayload_ProcessesCorrectly()
    {
        // Arrange - Simulating real payload from Dragino device
        var draginoPayload = new
        {
            end_device_ids = new
            {
                device_id = "dragino-lt-22222",
                dev_eui = "A84041D55182720B",
                application_ids = new { application_id = "weatherstation" }
            },
            uplink_message = new
            {
                decoded_payload = new
                {
                    Battery = 3.686,
                    Temperatur = 21.7
                },
                received_at = "2023-10-01T10:30:00.123456789Z",
                settings = new
                {
                    data_rate = new { lora = new { bandwidth = 125000, spreading_factor = 7 } },
                    frequency = "868100000"
                }
            }
        };
        var jsonElement = JsonSerializer.SerializeToElement(draginoPayload);

        _mockInfluxDbService.Setup(x => x.PostDataPoint(It.IsAny<JsonElement>()))
            .Verifiable();

        // Act
        var result = _controller.PostDataPoint(jsonElement);

        // Assert
        result.Should().BeOfType<OkResult>();
        _mockInfluxDbService.Verify(x => x.PostDataPoint(jsonElement), Times.Once);
    }

    [Fact]
    public void PostDataPoint_WithRealDecentlabPayload_ProcessesCorrectly()
    {
        // Arrange - Simulating real payload from Decentlab device
        var decentlabPayload = new
        {
            end_device_ids = new
            {
                device_id = "decentlab-dl-sht35",
                dev_eui = "70B3D57ED005B47D",
                application_ids = new { application_id = "weatherstation" }
            },
            uplink_message = new
            {
                decoded_payload = new
                {
                    analog_in_3 = 945,
                    relative_humidity_2 = 68,
                    temperature_1 = 19.8
                },
                received_at = "2023-10-01T10:30:00.123456789Z"
            }
        };
        var jsonElement = JsonSerializer.SerializeToElement(decentlabPayload);

        _mockInfluxDbService.Setup(x => x.PostDataPoint(It.IsAny<JsonElement>()))
            .Verifiable();

        // Act
        var result = _controller.PostDataPoint(jsonElement);

        // Assert
        result.Should().BeOfType<OkResult>();
        _mockInfluxDbService.Verify(x => x.PostDataPoint(jsonElement), Times.Once);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [InlineData(null)]
    [InlineData(123)]
    [InlineData("string")]
    public void PostDataPoint_WithVariousJsonValueTypes_HandlesAllTypes(object value)
    {
        // Arrange
        var jsonElement = JsonSerializer.SerializeToElement(value);

        _mockInfluxDbService.Setup(x => x.PostDataPoint(It.IsAny<JsonElement>()))
            .Verifiable();

        // Act
        var result = _controller.PostDataPoint(jsonElement);

        // Assert
        result.Should().BeOfType<OkResult>();
        _mockInfluxDbService.Verify(x => x.PostDataPoint(jsonElement), Times.Once);
    }
}