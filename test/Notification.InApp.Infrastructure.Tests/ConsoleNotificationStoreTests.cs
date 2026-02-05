using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Notification.InApp.Domain.Entities;
using Notification.InApp.Domain.Enums;
using Notification.InApp.Domain.ValueObjects;
using Notification.InApp.Infrastructure.Persistence;
using Xunit;

namespace Notification.InApp.Infrastructure.Tests;

public class ConsoleNotificationStoreTests
{
    private readonly ConsoleNotificationStore _store;

    public ConsoleNotificationStoreTests()
    {
        var loggerMock = new Mock<ILogger<ConsoleNotificationStore>>();
        _store = new ConsoleNotificationStore(loggerMock.Object);
    }

    [Fact]
    public async Task SaveAsync_ShouldStoreNotification()
    {
        // Arrange
        var notification = CreateTestNotification("user-1");

        // Act
        await _store.SaveAsync(notification);
        var result = await _store.GetByIdAsync(notification.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(notification.Id);
    }

    [Fact]
    public async Task GetByUserIdAsync_ShouldReturnUserNotifications()
    {
        // Arrange
        await _store.SaveAsync(CreateTestNotification("user-1"));
        await _store.SaveAsync(CreateTestNotification("user-1"));
        await _store.SaveAsync(CreateTestNotification("user-2"));

        // Act
        var result = await _store.GetByUserIdAsync("user-1", 1, 20);

        // Assert
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetByUserIdAsync_ShouldRespectPagination()
    {
        // Arrange
        for (int i = 0; i < 5; i++)
            await _store.SaveAsync(CreateTestNotification("user-1"));

        // Act
        var result = await _store.GetByUserIdAsync("user-1", 1, 2);

        // Assert
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetUnreadCountAsync_ShouldReturnCorrectCount()
    {
        // Arrange
        await _store.SaveAsync(CreateTestNotification("user-1"));
        await _store.SaveAsync(CreateTestNotification("user-1"));
        await _store.SaveAsync(CreateTestNotification("user-2"));

        // Act
        var count = await _store.GetUnreadCountAsync("user-1");

        // Assert
        count.Should().Be(2);
    }

    [Fact]
    public async Task MarkAsReadAsync_ShouldUpdateStatus()
    {
        // Arrange
        var notification = CreateTestNotification("user-1");
        await _store.SaveAsync(notification);

        // Act
        await _store.MarkAsReadAsync(notification.Id);
        var result = await _store.GetByIdAsync(notification.Id);

        // Assert
        result!.Status.Should().Be(NotificationStatus.Read);
    }

    [Fact]
    public async Task MarkAllAsReadAsync_ShouldUpdateAllUserNotifications()
    {
        // Arrange
        await _store.SaveAsync(CreateTestNotification("user-1"));
        await _store.SaveAsync(CreateTestNotification("user-1"));

        // Act
        await _store.MarkAllAsReadAsync("user-1");
        var unreadCount = await _store.GetUnreadCountAsync("user-1");

        // Assert
        unreadCount.Should().Be(0);
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveNotification()
    {
        // Arrange
        var notification = CreateTestNotification("user-1");
        await _store.SaveAsync(notification);

        // Act
        await _store.DeleteAsync(notification.Id);
        var result = await _store.GetByIdAsync(notification.Id);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistentId_ShouldReturnNull()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var result = await _store.GetByIdAsync(nonExistentId);

        // Assert
        result.Should().BeNull();
    }

    private static InAppNotification CreateTestNotification(string userId)
    {
        return InAppNotification.Create(
            Guid.NewGuid(),
            UserId.Create(userId),
            NotificationContent.Create("Test Title", "Test Body"));
    }
}
