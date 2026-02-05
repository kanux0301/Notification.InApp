using FluentAssertions;
using Notification.InApp.Domain.Entities;
using Notification.InApp.Domain.Enums;
using Notification.InApp.Domain.ValueObjects;
using Xunit;

namespace Notification.InApp.Domain.Tests;

public class InAppNotificationTests
{
    [Fact]
    public void Create_WithRequiredFields_ShouldSucceed()
    {
        // Arrange
        var id = Guid.NewGuid();
        var userId = UserId.Create("user-123");
        var content = NotificationContent.Create("Title", "Body");

        // Act
        var notification = InAppNotification.Create(id, userId, content);

        // Assert
        notification.Id.Should().Be(id);
        notification.UserId.Should().Be(userId);
        notification.Content.Should().Be(content);
        notification.Type.Should().Be(NotificationType.General);
        notification.Priority.Should().Be(NotificationPriority.Normal);
        notification.Status.Should().Be(NotificationStatus.Unread);
        notification.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        notification.ReadAt.Should().BeNull();
        notification.ExpiresAt.Should().BeNull();
    }

    [Fact]
    public void Create_WithAllFields_ShouldSucceed()
    {
        // Arrange
        var id = Guid.NewGuid();
        var userId = UserId.Create("user-123");
        var content = NotificationContent.Create("Order Shipped", "Your order #1234 has been shipped.");
        var expiresAt = DateTime.UtcNow.AddDays(7);
        var metadata = new Dictionary<string, string> { { "orderId", "1234" } };

        // Act
        var notification = InAppNotification.Create(
            id, userId, content,
            type: NotificationType.Success,
            priority: NotificationPriority.High,
            imageUrl: "https://example.com/icon.png",
            actionUrl: "/orders/1234",
            metadata: metadata,
            expiresAt: expiresAt);

        // Assert
        notification.Type.Should().Be(NotificationType.Success);
        notification.Priority.Should().Be(NotificationPriority.High);
        notification.ImageUrl.Should().Be("https://example.com/icon.png");
        notification.ActionUrl.Should().Be("/orders/1234");
        notification.Metadata.Should().ContainKey("orderId");
        notification.ExpiresAt.Should().Be(expiresAt);
    }

    [Fact]
    public void MarkAsRead_ShouldUpdateStatusAndReadAt()
    {
        // Arrange
        var notification = CreateTestNotification();

        // Act
        notification.MarkAsRead();

        // Assert
        notification.Status.Should().Be(NotificationStatus.Read);
        notification.ReadAt.Should().NotBeNull();
        notification.ReadAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MarkAsRead_WhenAlreadyRead_ShouldNotUpdateReadAt()
    {
        // Arrange
        var notification = CreateTestNotification();
        notification.MarkAsRead();
        var firstReadAt = notification.ReadAt;

        // Act
        notification.MarkAsRead();

        // Assert
        notification.ReadAt.Should().Be(firstReadAt);
    }

    [Fact]
    public void MarkAsArchived_ShouldUpdateStatus()
    {
        // Arrange
        var notification = CreateTestNotification();

        // Act
        notification.MarkAsArchived();

        // Assert
        notification.Status.Should().Be(NotificationStatus.Archived);
    }

    [Fact]
    public void Create_ShouldSetStatusToUnread()
    {
        // Arrange & Act
        var notification = CreateTestNotification();

        // Assert
        notification.Status.Should().Be(NotificationStatus.Unread);
    }

    private static InAppNotification CreateTestNotification()
    {
        return InAppNotification.Create(
            Guid.NewGuid(),
            UserId.Create("user-123"),
            NotificationContent.Create("Test", "Test body"));
    }
}
