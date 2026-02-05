using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Notification.InApp.Domain.Entities;
using Notification.InApp.Domain.Services;

namespace Notification.InApp.Infrastructure.Hubs;

public class SignalRNotificationHubService : INotificationHub
{
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly ILogger<SignalRNotificationHubService> _logger;

    public SignalRNotificationHubService(
        IHubContext<NotificationHub> hubContext,
        ILogger<SignalRNotificationHubService> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task SendToUserAsync(string userId, InAppNotification notification, CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            id = notification.Id,
            userId = notification.UserId.Value,
            title = notification.Content.Title,
            body = notification.Content.Body,
            type = notification.Type.ToString(),
            priority = notification.Priority.ToString(),
            imageUrl = notification.ImageUrl,
            actionUrl = notification.ActionUrl,
            metadata = notification.Metadata,
            createdAt = notification.CreatedAt,
            expiresAt = notification.ExpiresAt
        };

        await _hubContext.Clients
            .Group($"user_{userId}")
            .SendAsync("ReceiveNotification", payload, cancellationToken);

        _logger.LogInformation(
            "Sent notification {NotificationId} to user {UserId} via SignalR",
            notification.Id,
            userId);
    }

    public async Task SendUnreadCountAsync(string userId, int count, CancellationToken cancellationToken = default)
    {
        await _hubContext.Clients
            .Group($"user_{userId}")
            .SendAsync("UnreadCountUpdated", count, cancellationToken);
    }
}
