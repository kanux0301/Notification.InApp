using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Notification.InApp.Domain.Entities;
using Notification.InApp.Domain.Enums;
using Notification.InApp.Domain.Services;
using Notification.InApp.Domain.ValueObjects;
using Notification.InApp.Infrastructure.Configuration;

namespace Notification.InApp.Infrastructure.Persistence;

public class MongoDbNotificationStore : INotificationStore
{
    private readonly IMongoCollection<NotificationDocument> _collection;
    private readonly ILogger<MongoDbNotificationStore> _logger;

    public MongoDbNotificationStore(
        IOptions<MongoDbOptions> options,
        ILogger<MongoDbNotificationStore> logger)
    {
        _logger = logger;
        var client = new MongoClient(options.Value.ConnectionString);
        var database = client.GetDatabase(options.Value.DatabaseName);
        _collection = database.GetCollection<NotificationDocument>(options.Value.CollectionName);

        CreateIndexes();
    }

    private void CreateIndexes()
    {
        var indexModels = new List<CreateIndexModel<NotificationDocument>>
        {
            new(Builders<NotificationDocument>.IndexKeys
                .Ascending(d => d.UserId)
                .Descending(d => d.CreatedAt)),
            new(Builders<NotificationDocument>.IndexKeys
                .Ascending(d => d.UserId)
                .Ascending(d => d.Status)),
            new(Builders<NotificationDocument>.IndexKeys
                .Ascending(d => d.ExpiresAt),
                new CreateIndexOptions
                {
                    ExpireAfter = TimeSpan.Zero,
                    Sparse = true
                })
        };

        _collection.Indexes.CreateMany(indexModels);
    }

    public async Task<InAppNotification?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var document = await _collection
            .Find(d => d.Id == id)
            .FirstOrDefaultAsync(cancellationToken);

        return document?.ToEntity();
    }

    public async Task<IReadOnlyList<InAppNotification>> GetByUserIdAsync(
        string userId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var documents = await _collection
            .Find(d => d.UserId == userId)
            .SortByDescending(d => d.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(cancellationToken);

        return documents.Select(d => d.ToEntity()).ToList().AsReadOnly();
    }

    public async Task<int> GetUnreadCountAsync(string userId, CancellationToken cancellationToken = default)
    {
        var count = await _collection
            .CountDocumentsAsync(
                d => d.UserId == userId && d.Status == (int)NotificationStatus.Unread,
                cancellationToken: cancellationToken);

        return (int)count;
    }

    public async Task SaveAsync(InAppNotification notification, CancellationToken cancellationToken = default)
    {
        var document = NotificationDocument.FromEntity(notification);
        await _collection.InsertOneAsync(document, cancellationToken: cancellationToken);

        _logger.LogInformation(
            "Saved notification {NotificationId} for user {UserId}",
            notification.Id,
            notification.UserId.Value);
    }

    public async Task MarkAsReadAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var update = Builders<NotificationDocument>.Update
            .Set(d => d.Status, (int)NotificationStatus.Read)
            .Set(d => d.ReadAt, DateTime.UtcNow);

        await _collection.UpdateOneAsync(d => d.Id == id, update, cancellationToken: cancellationToken);
    }

    public async Task MarkAllAsReadAsync(string userId, CancellationToken cancellationToken = default)
    {
        var filter = Builders<NotificationDocument>.Filter.Where(
            d => d.UserId == userId && d.Status == (int)NotificationStatus.Unread);

        var update = Builders<NotificationDocument>.Update
            .Set(d => d.Status, (int)NotificationStatus.Read)
            .Set(d => d.ReadAt, DateTime.UtcNow);

        var result = await _collection.UpdateManyAsync(filter, update, cancellationToken: cancellationToken);

        _logger.LogInformation(
            "Marked {Count} notifications as read for user {UserId}",
            result.ModifiedCount,
            userId);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _collection.DeleteOneAsync(d => d.Id == id, cancellationToken);
    }
}

internal class NotificationDocument
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Body { get; set; } = null!;
    public int Type { get; set; }
    public int Priority { get; set; }
    public int Status { get; set; }
    public string? ImageUrl { get; set; }
    public string? ActionUrl { get; set; }
    public Dictionary<string, string>? Metadata { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReadAt { get; set; }
    public DateTime? ExpiresAt { get; set; }

    public static NotificationDocument FromEntity(InAppNotification entity) => new()
    {
        Id = entity.Id,
        UserId = entity.UserId.Value,
        Title = entity.Content.Title,
        Body = entity.Content.Body,
        Type = (int)entity.Type,
        Priority = (int)entity.Priority,
        Status = (int)entity.Status,
        ImageUrl = entity.ImageUrl,
        ActionUrl = entity.ActionUrl,
        Metadata = entity.Metadata,
        CreatedAt = entity.CreatedAt,
        ReadAt = entity.ReadAt,
        ExpiresAt = entity.ExpiresAt
    };

    public InAppNotification ToEntity()
    {
        return InAppNotification.Create(
            id: Id,
            userId: Domain.ValueObjects.UserId.Create(UserId),
            content: NotificationContent.Create(Title, Body),
            type: (NotificationType)Type,
            priority: (NotificationPriority)Priority,
            imageUrl: ImageUrl,
            actionUrl: ActionUrl,
            metadata: Metadata,
            expiresAt: ExpiresAt);
    }
}
