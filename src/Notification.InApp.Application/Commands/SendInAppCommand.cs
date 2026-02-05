using Microsoft.Extensions.Logging;
using Notification.InApp.Application.Common.Messaging;
using Notification.InApp.Domain.Entities;
using Notification.InApp.Domain.Enums;
using Notification.InApp.Domain.Services;
using Notification.InApp.Domain.ValueObjects;

namespace Notification.InApp.Application.Commands;

public class SendInAppCommand
{
    private readonly INotificationStore _store;
    private readonly INotificationHub _hub;
    private readonly ILogger<SendInAppCommand> _logger;

    public SendInAppCommand(
        INotificationStore store,
        INotificationHub hub,
        ILogger<SendInAppCommand> logger)
    {
        _store = store;
        _hub = hub;
        _logger = logger;
    }

    public async Task ExecuteAsync(SendInAppMessage message, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Processing in-app notification {NotificationId} for user {UserId}",
            message.NotificationId,
            message.UserId);

        try
        {
            var userId = UserId.Create(message.UserId);
            var content = NotificationContent.Create(message.Title, message.Body);

            var type = Enum.TryParse<NotificationType>(message.Type, true, out var parsedType)
                ? parsedType
                : NotificationType.General;

            var priority = Enum.IsDefined(typeof(NotificationPriority), message.Priority)
                ? (NotificationPriority)message.Priority
                : NotificationPriority.Normal;

            var notification = InAppNotification.Create(
                id: message.NotificationId,
                userId: userId,
                content: content,
                type: type,
                priority: priority,
                imageUrl: message.ImageUrl,
                actionUrl: message.ActionUrl,
                metadata: message.Metadata,
                expiresAt: message.ExpiresAt);

            await _store.SaveAsync(notification, cancellationToken);

            _logger.LogInformation(
                "Notification {NotificationId} saved for user {UserId}",
                message.NotificationId,
                message.UserId);

            await _hub.SendToUserAsync(message.UserId, notification, cancellationToken);

            var unreadCount = await _store.GetUnreadCountAsync(message.UserId, cancellationToken);
            await _hub.SendUnreadCountAsync(message.UserId, unreadCount, cancellationToken);

            _logger.LogInformation(
                "Notification {NotificationId} delivered to user {UserId} via SignalR (unread: {UnreadCount})",
                message.NotificationId,
                message.UserId,
                unreadCount);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(
                ex,
                "Validation failed for notification {NotificationId}: {Error}",
                message.NotificationId,
                ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to process notification {NotificationId} for user {UserId}",
                message.NotificationId,
                message.UserId);
            throw;
        }
    }
}
