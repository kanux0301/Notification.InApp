using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Notification.InApp.Application.Commands;
using Notification.InApp.Application.Common.Messaging;
using Notification.InApp.Domain.Entities;
using Notification.InApp.Domain.Services;
using Xunit;

namespace Notification.InApp.Application.Tests;

public class SendInAppCommandTests
{
    private readonly Mock<INotificationStore> _storeMock;
    private readonly Mock<INotificationHub> _hubMock;
    private readonly Mock<ILogger<SendInAppCommand>> _loggerMock;
    private readonly SendInAppCommand _command;

    public SendInAppCommandTests()
    {
        _storeMock = new Mock<INotificationStore>();
        _hubMock = new Mock<INotificationHub>();
        _loggerMock = new Mock<ILogger<SendInAppCommand>>();
        _command = new SendInAppCommand(_storeMock.Object, _hubMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task ExecuteAsync_WithValidMessage_ShouldSaveAndNotify()
    {
        // Arrange
        var message = CreateTestMessage();
        _storeMock.Setup(s => s.GetUnreadCountAsync("user-123", It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        await _command.ExecuteAsync(message, CancellationToken.None);

        // Assert
        _storeMock.Verify(s => s.SaveAsync(It.IsAny<InAppNotification>(), It.IsAny<CancellationToken>()), Times.Once);
        _hubMock.Verify(h => h.SendToUserAsync("user-123", It.IsAny<InAppNotification>(), It.IsAny<CancellationToken>()), Times.Once);
        _hubMock.Verify(h => h.SendUnreadCountAsync("user-123", 1, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_WithInvalidUserId_ShouldThrowArgumentException()
    {
        // Arrange
        var message = CreateTestMessage() with { UserId = "" };

        // Act
        var act = () => _command.ExecuteAsync(message, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task ExecuteAsync_WithInvalidTitle_ShouldThrowArgumentException()
    {
        // Arrange
        var message = CreateTestMessage() with { Title = "" };

        // Act
        var act = () => _command.ExecuteAsync(message, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task ExecuteAsync_WhenStoreFails_ShouldThrow()
    {
        // Arrange
        var message = CreateTestMessage();
        _storeMock.Setup(s => s.SaveAsync(It.IsAny<InAppNotification>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var act = () => _command.ExecuteAsync(message, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<Exception>().WithMessage("Database error");
    }

    [Fact]
    public async Task ExecuteAsync_ShouldSendUnreadCountAfterSave()
    {
        // Arrange
        var message = CreateTestMessage();
        _storeMock.Setup(s => s.GetUnreadCountAsync("user-123", It.IsAny<CancellationToken>()))
            .ReturnsAsync(5);

        // Act
        await _command.ExecuteAsync(message, CancellationToken.None);

        // Assert
        _hubMock.Verify(h => h.SendUnreadCountAsync("user-123", 5, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_WithUnknownType_ShouldDefaultToGeneral()
    {
        // Arrange
        var message = CreateTestMessage() with { Type = "UnknownType" };
        _storeMock.Setup(s => s.GetUnreadCountAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        // Act
        await _command.ExecuteAsync(message, CancellationToken.None);

        // Assert
        _storeMock.Verify(s => s.SaveAsync(
            It.Is<InAppNotification>(n => n.Type == Domain.Enums.NotificationType.General),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    private static SendInAppMessage CreateTestMessage() => new(
        NotificationId: Guid.NewGuid(),
        UserId: "user-123",
        Title: "Test Notification",
        Body: "This is a test notification body.",
        Type: "Info",
        Priority: 1,
        ImageUrl: null,
        ActionUrl: null,
        Metadata: null,
        ExpiresAt: null);
}
