using Notification.InApp.Domain.Entities;

namespace Notification.InApp.Domain.Services;

public interface INotificationHub
{
    Task SendToUserAsync(string userId, InAppNotification notification, CancellationToken cancellationToken = default);
    Task SendUnreadCountAsync(string userId, int count, CancellationToken cancellationToken = default);
}
