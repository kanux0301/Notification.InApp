namespace Notification.InApp.Domain.ValueObjects;

public record UserId
{
    public string Value { get; }

    private UserId(string value) => Value = value;

    public static UserId Create(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("User ID cannot be empty", nameof(userId));

        return new UserId(userId.Trim());
    }

    public override string ToString() => Value;
}
