using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Notification.InApp.Application.Commands;
using Notification.InApp.Application.Common.Messaging;
using Xunit;

namespace Notification.InApp.Worker.Tests;

public class WorkerTests
{
    private readonly Mock<IMessageConsumer> _messageConsumerMock;
    private readonly Mock<IServiceScopeFactory> _scopeFactoryMock;
    private readonly Mock<ILogger<Worker>> _loggerMock;
    private readonly Worker _worker;

    public WorkerTests()
    {
        _messageConsumerMock = new Mock<IMessageConsumer>();
        _scopeFactoryMock = new Mock<IServiceScopeFactory>();
        _loggerMock = new Mock<ILogger<Worker>>();
        _worker = new Worker(_messageConsumerMock.Object, _scopeFactoryMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldStartMessageConsumer()
    {
        // Arrange
        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));

        // Act
        await _worker.StartAsync(cts.Token);
        await Task.Delay(50);
        await _worker.StopAsync(CancellationToken.None);

        // Assert
        _messageConsumerMock.Verify(
            c => c.StartAsync(It.IsAny<Func<SendInAppMessage, CancellationToken, Task>>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task StopAsync_ShouldStopMessageConsumer()
    {
        // Arrange
        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));
        await _worker.StartAsync(cts.Token);
        await Task.Delay(50);

        // Act
        await _worker.StopAsync(CancellationToken.None);

        // Assert
        _messageConsumerMock.Verify(
            c => c.StopAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldLogStartMessage()
    {
        // Arrange
        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));

        // Act
        await _worker.StartAsync(cts.Token);
        await Task.Delay(50);
        await _worker.StopAsync(CancellationToken.None);

        // Assert
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("starting")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}
