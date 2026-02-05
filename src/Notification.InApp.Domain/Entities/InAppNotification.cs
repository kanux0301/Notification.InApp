using Notification.InApp.Domain.Enums;
using Notification.InApp.Domain.ValueObjects;

namespace Notification.InApp.Domain.Entities;

public class InAppNotification
{
    public Guid Id { get; private set; }
    public UserId UserId { get; private set; } = null!;
    public NotificationContent Content { get; private set; } = null!;
    public NotificationType Type { get; private set; }
    public NotificationPriority Priority { get; private set; }
    public NotificationStatus Status { get; private set; }
    public string? ImageUrl { get; private set; }
    public string? ActionUrl { get; private set; }
    public Dictionary<string, string>? Metadata { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ReadAt { get; private set; }
    public DateTime? ExpiresAt { get; private set; }

    private InAppNotification() { }

    public static InAppNotification Create(
        Guid id,
        UserId userId,
        NotificationContent content,
        NotificationType type = NotificationType.General,
        NotificationPriority priority = NotificationPriority.Normal,
        string? imageUrl = null,
        string? actionUrl = null,
        Dictionary<string, string>? metadata = null,
        DateTime? expiresAt = null)
    {
        return new InAppNotification
        {
            Id = id,
            UserId = userId,
            Content = content,
            Type = type,
            Priority = priority,
            Status = NotificationStatus.Unread,
            ImageUrl = imageUrl,
            ActionUrl = actionUrl,
            Metadata = metadata,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = expiresAt
        };
    }

    public void MarkAsRead()
    {
        if (Status == NotificationStatus.Read)
            return;

        Status = NotificationStatus.Read;
        ReadAt = DateTime.UtcNow;
    }

    public void MarkAsArchived()
    {
        Status = NotificationStatus.Archived;
    }
}
