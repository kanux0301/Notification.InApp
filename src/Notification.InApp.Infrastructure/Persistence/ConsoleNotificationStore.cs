using Microsoft.Extensions.Logging;
using Notification.InApp.Domain.Entities;
using Notification.InApp.Domain.Enums;
using Notification.InApp.Domain.Services;

namespace Notification.InApp.Infrastructure.Persistence;

public class ConsoleNotificationStore : INotificationStore
{
    private readonly ILogger<ConsoleNotificationStore> _logger;
    private readonly List<InAppNotification> _notifications = [];

    public ConsoleNotificationStore(ILogger<ConsoleNotificationStore> logger)
    {
        _logger = logger;
    }

    public Task<InAppNotification?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var notification = _notifications.FirstOrDefault(n => n.Id == id);
        return Task.FromResult(notification);
    }

    public Task<IReadOnlyList<InAppNotification>> GetByUserIdAsync(
        string userId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var result = _notifications
            .Where(n => n.UserId.Value == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList()
            .AsReadOnly();

        return Task.FromResult<IReadOnlyList<InAppNotification>>(result);
    }

    public Task<int> GetUnreadCountAsync(string userId, CancellationToken cancellationToken = default)
    {
        var count = _notifications.Count(n => n.UserId.Value == userId && n.Status == NotificationStatus.Unread);
        return Task.FromResult(count);
    }

    public Task SaveAsync(InAppNotification notification, CancellationToken cancellationToken = default)
    {
        _notifications.Add(notification);
        _logger.LogInformation(
            "[Console Store] Saved notification {Id} for user {UserId}: {Title}",
            notification.Id,
            notification.UserId.Value,
            notification.Content.Title);
        return Task.CompletedTask;
    }

    public Task MarkAsReadAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var notification = _notifications.FirstOrDefault(n => n.Id == id);
        notification?.MarkAsRead();
        _logger.LogInformation("[Console Store] Marked notification {Id} as read", id);
        return Task.CompletedTask;
    }

    public Task MarkAllAsReadAsync(string userId, CancellationToken cancellationToken = default)
    {
        var unread = _notifications.Where(n => n.UserId.Value == userId && n.Status == NotificationStatus.Unread);
        foreach (var notification in unread)
            notification.MarkAsRead();

        _logger.LogInformation("[Console Store] Marked all notifications as read for user {UserId}", userId);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _notifications.RemoveAll(n => n.Id == id);
        _logger.LogInformation("[Console Store] Deleted notification {Id}", id);
        return Task.CompletedTask;
    }
}
