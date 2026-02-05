using Notification.InApp.Domain.Entities;
using Notification.InApp.Domain.Services;

namespace Notification.InApp.Application.Queries;

public class GetUserNotificationsQuery
{
    private readonly INotificationStore _store;

    public GetUserNotificationsQuery(INotificationStore store)
    {
        _store = store;
    }

    public async Task<IReadOnlyList<InAppNotification>> ExecuteAsync(
        string userId,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        return await _store.GetByUserIdAsync(userId, page, pageSize, cancellationToken);
    }
}
