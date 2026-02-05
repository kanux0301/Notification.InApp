using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Notification.InApp.Domain.Entities;
using Notification.InApp.Domain.ValueObjects;
using Notification.InApp.Infrastructure.Hubs;
using Xunit;

namespace Notification.InApp.Infrastructure.Tests;

public class ConsoleNotificationHubServiceTests
{
    private readonly ConsoleNotificationHubService _hubService;

    public ConsoleNotificationHubServiceTests()
    {
        var loggerMock = new Mock<ILogger<ConsoleNotificationHubService>>();
        _hubService = new ConsoleNotificationHubService(loggerMock.Object);
    }

    [Fact]
    public async Task SendToUserAsync_ShouldCompleteSuccessfully()
    {
        // Arrange
        var notification = InAppNotification.Create(
            Guid.NewGuid(),
            UserId.Create("user-123"),
            NotificationContent.Create("Test", "Test body"));

        // Act
        var act = () => _hubService.SendToUserAsync("user-123", notification);

        // Assert
        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task SendUnreadCountAsync_ShouldCompleteSuccessfully()
    {
        // Arrange
        var userId = "user-123";
        var count = 5;

        // Act
        var act = () => _hubService.SendUnreadCountAsync(userId, count);

        // Assert
        await act.Should().NotThrowAsync();
    }
}
