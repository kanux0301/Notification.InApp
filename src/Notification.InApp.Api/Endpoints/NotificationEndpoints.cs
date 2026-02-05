using Notification.InApp.Application.Queries;
using Notification.InApp.Domain.Services;

namespace Notification.InApp.Api.Endpoints;

public static class NotificationEndpoints
{
    public static void MapNotificationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/notifications");

        group.MapGet("/{userId}", async (
            string userId,
            int? page,
            int? pageSize,
            GetUserNotificationsQuery query,
            CancellationToken cancellationToken) =>
        {
            var notifications = await query.ExecuteAsync(
                userId,
                page ?? 1,
                pageSize ?? 20,
                cancellationToken);

            return Results.Ok(notifications.Select(n => new
            {
                id = n.Id,
                userId = n.UserId.Value,
                title = n.Content.Title,
                body = n.Content.Body,
                type = n.Type.ToString(),
                priority = n.Priority.ToString(),
                status = n.Status.ToString(),
                imageUrl = n.ImageUrl,
                actionUrl = n.ActionUrl,
                metadata = n.Metadata,
                createdAt = n.CreatedAt,
                readAt = n.ReadAt,
                expiresAt = n.ExpiresAt
            }));
        });

        group.MapGet("/{userId}/unread-count", async (
            string userId,
            GetUnreadCountQuery query,
            CancellationToken cancellationToken) =>
        {
            var count = await query.ExecuteAsync(userId, cancellationToken);
            return Results.Ok(new { count });
        });

        group.MapPatch("/{id:guid}/read", async (
            Guid id,
            INotificationStore store,
            CancellationToken cancellationToken) =>
        {
            var notification = await store.GetByIdAsync(id, cancellationToken);
            if (notification is null)
                return Results.NotFound();

            await store.MarkAsReadAsync(id, cancellationToken);
            return Results.NoContent();
        });

        group.MapPatch("/{userId}/read-all", async (
            string userId,
            INotificationStore store,
            CancellationToken cancellationToken) =>
        {
            await store.MarkAllAsReadAsync(userId, cancellationToken);
            return Results.NoContent();
        });

        group.MapDelete("/{id:guid}", async (
            Guid id,
            INotificationStore store,
            CancellationToken cancellationToken) =>
        {
            var notification = await store.GetByIdAsync(id, cancellationToken);
            if (notification is null)
                return Results.NotFound();

            await store.DeleteAsync(id, cancellationToken);
            return Results.NoContent();
        });
    }
}
