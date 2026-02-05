using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Notification.InApp.Application.Commands;
using Notification.InApp.Application.Common.Messaging;
using Notification.InApp.Domain.Enums;
using Notification.InApp.Domain.Services;
using Notification.InApp.Infrastructure.Hubs;
using Notification.InApp.Infrastructure.Persistence;
using Xunit;

namespace Notification.InApp.Integration.Tests;

public class InAppNotificationIntegrationTests
{
    [Fact]
    public async Task SendInAppCommand_ShouldSaveAndNotify()
    {
        // Arrange
        var storeLogger = new Mock<ILogger<ConsoleNotificationStore>>();
        var hubLogger = new Mock<ILogger<ConsoleNotificationHubService>>();
        var commandLogger = new Mock<ILogger<SendInAppCommand>>();

        var store = new ConsoleNotificationStore(storeLogger.Object);
        var hub = new ConsoleNotificationHubService(hubLogger.Object);
        var command = new SendInAppCommand(store, hub, commandLogger.Object);

        var message = new SendInAppMessage(
            NotificationId: Guid.NewGuid(),
            UserId: "user-123",
            Title: "Integration Test",
            Body: "This is an integration test notification.",
            Type: "Success",
            Priority: 2,
            ImageUrl: null,
            ActionUrl: "/test",
            Metadata: new Dictionary<string, string> { { "test", "true" } },
            ExpiresAt: null);

        // Act
        await command.ExecuteAsync(message, CancellationToken.None);

        // Assert
        var saved = await store.GetByIdAsync(message.NotificationId);
        saved.Should().NotBeNull();
        saved!.Content.Title.Should().Be("Integration Test");
        saved.Type.Should().Be(NotificationType.Success);
        saved.Priority.Should().Be(NotificationPriority.High);
        saved.ActionUrl.Should().Be("/test");
    }

    [Fact]
    public async Task FullWorkflow_CreateReadMarkDelete()
    {
        // Arrange
        var storeLogger = new Mock<ILogger<ConsoleNotificationStore>>();
        var hubLogger = new Mock<ILogger<ConsoleNotificationHubService>>();
        var commandLogger = new Mock<ILogger<SendInAppCommand>>();

        var store = new ConsoleNotificationStore(storeLogger.Object);
        var hub = new ConsoleNotificationHubService(hubLogger.Object);
        var command = new SendInAppCommand(store, hub, commandLogger.Object);

        var message = new SendInAppMessage(
            Guid.NewGuid(), "user-456", "Workflow Test", "Testing full workflow.",
            "Info", 1, null, null, null, null);

        // Act - Create
        await command.ExecuteAsync(message, CancellationToken.None);

        // Assert - Verify created as unread
        var unreadCount = await store.GetUnreadCountAsync("user-456");
        unreadCount.Should().Be(1);

        // Act - Mark as read
        await store.MarkAsReadAsync(message.NotificationId);

        // Assert - Verify read
        var readCount = await store.GetUnreadCountAsync("user-456");
        readCount.Should().Be(0);
        var readNotification = await store.GetByIdAsync(message.NotificationId);
        readNotification!.Status.Should().Be(NotificationStatus.Read);

        // Act - Delete
        await store.DeleteAsync(message.NotificationId);

        // Assert - Verify deleted
        var deleted = await store.GetByIdAsync(message.NotificationId);
        deleted.Should().BeNull();
    }

    [Fact]
    public async Task MultipleNotifications_ShouldTrackUnreadCountCorrectly()
    {
        // Arrange
        var storeLogger = new Mock<ILogger<ConsoleNotificationStore>>();
        var hubLogger = new Mock<ILogger<ConsoleNotificationHubService>>();
        var commandLogger = new Mock<ILogger<SendInAppCommand>>();

        var store = new ConsoleNotificationStore(storeLogger.Object);
        var hub = new ConsoleNotificationHubService(hubLogger.Object);
        var command = new SendInAppCommand(store, hub, commandLogger.Object);

        // Act - Send 3 notifications
        for (int i = 1; i <= 3; i++)
        {
            await command.ExecuteAsync(new SendInAppMessage(
                Guid.NewGuid(), "user-789", $"Notification {i}", $"Body {i}",
                "Info", 1, null, null, null, null), CancellationToken.None);
        }

        // Assert - 3 unread
        var unreadCount = await store.GetUnreadCountAsync("user-789");
        unreadCount.Should().Be(3);

        // Act - Mark all as read
        await store.MarkAllAsReadAsync("user-789");

        // Assert - 0 unread
        unreadCount = await store.GetUnreadCountAsync("user-789");
        unreadCount.Should().Be(0);
    }
}
