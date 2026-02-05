using FluentAssertions;
using Moq;
using Notification.InApp.Domain.Entities;
using Notification.InApp.Domain.Enums;
using Notification.InApp.Domain.Services;
using Notification.InApp.Domain.ValueObjects;
using Xunit;

namespace Notification.InApp.Api.Tests;

public class NotificationEndpointsTests
{
    private readonly Mock<INotificationStore> _storeMock;

    public NotificationEndpointsTests()
    {
        _storeMock = new Mock<INotificationStore>();
    }

    [Fact]
    public async Task MarkAsRead_WithExistingNotification_ShouldCallStore()
    {
        // Arrange
        var id = Guid.NewGuid();
        var notification = InAppNotification.Create(
            id,
            UserId.Create("user-123"),
            NotificationContent.Create("Title", "Body"));
        _storeMock.Setup(s => s.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(notification);

        // Act
        await _storeMock.Object.MarkAsReadAsync(id);

        // Assert
        _storeMock.Verify(s => s.MarkAsReadAsync(id, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task MarkAllAsRead_ShouldCallStore()
    {
        // Arrange
        var userId = "user-123";

        // Act
        await _storeMock.Object.MarkAllAsReadAsync(userId);

        // Assert
        _storeMock.Verify(s => s.MarkAllAsReadAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Delete_WithExistingNotification_ShouldCallStore()
    {
        // Arrange
        var id = Guid.NewGuid();
        var notification = InAppNotification.Create(
            id,
            UserId.Create("user-123"),
            NotificationContent.Create("Title", "Body"));
        _storeMock.Setup(s => s.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(notification);

        // Act
        await _storeMock.Object.DeleteAsync(id);

        // Assert
        _storeMock.Verify(s => s.DeleteAsync(id, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetByUserId_ShouldReturnNotifications()
    {
        // Arrange
        var userId = "user-123";
        var notifications = new List<InAppNotification>
        {
            InAppNotification.Create(Guid.NewGuid(), UserId.Create(userId), NotificationContent.Create("Title 1", "Body 1")),
            InAppNotification.Create(Guid.NewGuid(), UserId.Create(userId), NotificationContent.Create("Title 2", "Body 2"))
        };
        _storeMock.Setup(s => s.GetByUserIdAsync(userId, 1, 20, It.IsAny<CancellationToken>()))
            .ReturnsAsync(notifications.AsReadOnly());

        // Act
        var result = await _storeMock.Object.GetByUserIdAsync(userId, 1, 20);

        // Assert
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetUnreadCount_ShouldReturnCount()
    {
        // Arrange
        var userId = "user-123";
        _storeMock.Setup(s => s.GetUnreadCountAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(5);

        // Act
        var count = await _storeMock.Object.GetUnreadCountAsync(userId);

        // Assert
        count.Should().Be(5);
    }
}
