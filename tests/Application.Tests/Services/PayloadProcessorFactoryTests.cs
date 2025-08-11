using Application.Services;
using FluentAssertions;
using Xunit;

namespace Application.Tests.Services;

public class PayloadProcessorFactoryTests
{
    private readonly PayloadProcessorFactory _factory;

    public PayloadProcessorFactoryTests()
    {
        _factory = new PayloadProcessorFactory();
    }

    [Theory]
    [InlineData("dragino-sensor-1")]
    [InlineData("device-dragino-temp")]
    [InlineData("dragino_device")]
    public void GetProcessor_WithDraginoDeviceId_ReturnsDraginoProcessor(string deviceId)
    {
        // Act
        var processor = _factory.GetProcessor(deviceId);

        // Assert
        processor.Should().NotBeNull();
        processor.CanProcess(deviceId).Should().BeTrue();
        processor.GetType().Name.Should().Be("DraginoPayloadProcessor");
    }

    [Theory]
    [InlineData("decentlab-sensor-1")]
    [InlineData("device-decentlab-temp")]
    [InlineData("decentlab_device")]
    public void GetProcessor_WithDecentlabDeviceId_ReturnsDecentlabProcessor(string deviceId)
    {
        // Act
        var processor = _factory.GetProcessor(deviceId);

        // Assert
        processor.Should().NotBeNull();
        processor.CanProcess(deviceId).Should().BeTrue();
        processor.GetType().Name.Should().Be("DecentlabPayloadProcessor");
    }

    [Theory]
    [InlineData("liard-sensor-1")]
    [InlineData("device-liard-temp")]
    [InlineData("liard_device")]
    public void GetProcessor_WithLiardDeviceId_ReturnsLiardProcessor(string deviceId)
    {
        // Act
        var processor = _factory.GetProcessor(deviceId);

        // Assert
        processor.Should().NotBeNull();
        processor.CanProcess(deviceId).Should().BeTrue();
        processor.GetType().Name.Should().Be("LiardPayloadProcessor");
    }

    [Theory]
    [InlineData("unknown-device")]
    [InlineData("random-sensor")]
    [InlineData("other-manufacturer")]
    public void GetProcessor_WithUnknownDeviceId_ThrowsInvalidOperationException(string deviceId)
    {
        // Act & Assert
        var act = () => _factory.GetProcessor(deviceId);
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("No processor found for the device.");
    }

    [Fact]
    public void GetProcessor_WithNullDeviceId_ThrowsInvalidOperationException()
    {
        // Act & Assert
        var act = () => _factory.GetProcessor(null);
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("No processor found for the device.");
    }

    [Fact]
    public void GetProcessor_WithEmptyDeviceId_ThrowsInvalidOperationException()
    {
        // Act & Assert
        var act = () => _factory.GetProcessor(string.Empty);
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("No processor found for the device.");
    }

    [Fact]
    public void GetProcessor_AllProcessorsRegistered_ReturnsCorrectProcessorTypes()
    {
        // Arrange
        var expectedProcessors = new[]
        {
            ("dragino-test", "DraginoPayloadProcessor"),
            ("decentlab-test", "DecentlabPayloadProcessor"),
            ("liard-test", "LiardPayloadProcessor")
        };

        // Act & Assert
        foreach (var (deviceId, expectedType) in expectedProcessors)
        {
            var processor = _factory.GetProcessor(deviceId);
            processor.GetType().Name.Should().Be(expectedType);
            processor.CanProcess(deviceId).Should().BeTrue();
        }
    }
}