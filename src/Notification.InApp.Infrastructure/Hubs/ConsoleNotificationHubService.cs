using Microsoft.Extensions.Logging;
using Notification.InApp.Domain.Entities;
using Notification.InApp.Domain.Services;

namespace Notification.InApp.Infrastructure.Hubs;

public class ConsoleNotificationHubService : INotificationHub
{
    private readonly ILogger<ConsoleNotificationHubService> _logger;

    public ConsoleNotificationHubService(ILogger<ConsoleNotificationHubService> logger)
    {
        _logger = logger;
    }

    public Task SendToUserAsync(string userId, InAppNotification notification, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[Console Hub] Notification for user {UserId}: [{Type}] {Title} - {Body}",
            userId,
            notification.Type,
            notification.Content.Title,
            notification.Content.Body);
        return Task.CompletedTask;
    }

    public Task SendUnreadCountAsync(string userId, int count, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[Console Hub] Unread count for user {UserId}: {Count}",
            userId,
            count);
        return Task.CompletedTask;
    }
}
