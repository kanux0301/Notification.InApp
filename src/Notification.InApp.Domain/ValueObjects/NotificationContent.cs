namespace Notification.InApp.Domain.ValueObjects;

public record NotificationContent
{
    public const int MaxTitleLength = 200;
    public const int MaxBodyLength = 2000;

    public string Title { get; }
    public string Body { get; }

    private NotificationContent(string title, string body)
    {
        Title = title;
        Body = body;
    }

    public static NotificationContent Create(string title, string body)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty", nameof(title));

        if (title.Length > MaxTitleLength)
            throw new ArgumentException($"Title cannot exceed {MaxTitleLength} characters", nameof(title));

        if (string.IsNullOrWhiteSpace(body))
            throw new ArgumentException("Body cannot be empty", nameof(body));

        if (body.Length > MaxBodyLength)
            throw new ArgumentException($"Body cannot exceed {MaxBodyLength} characters", nameof(body));

        return new NotificationContent(title.Trim(), body.Trim());
    }
}
