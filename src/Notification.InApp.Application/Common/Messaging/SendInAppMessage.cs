namespace Notification.InApp.Application.Common.Messaging;

public record SendInAppMessage(
    Guid NotificationId,
    string UserId,
    string Title,
    string Body,
    string? Type,
    int Priority,
    string? ImageUrl,
    string? ActionUrl,
    Dictionary<string, string>? Metadata,
    DateTime? ExpiresAt);
