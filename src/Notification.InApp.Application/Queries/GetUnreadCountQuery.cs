using Notification.InApp.Domain.Services;

namespace Notification.InApp.Application.Queries;

public class GetUnreadCountQuery
{
    private readonly INotificationStore _store;

    public GetUnreadCountQuery(INotificationStore store)
    {
        _store = store;
    }

    public async Task<int> ExecuteAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await _store.GetUnreadCountAsync(userId, cancellationToken);
    }
}
