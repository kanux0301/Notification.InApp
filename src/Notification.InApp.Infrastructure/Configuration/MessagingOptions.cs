namespace Notification.InApp.Infrastructure.Configuration;

public class MessagingOptions
{
    public const string SectionName = "Messaging";

    public string Provider { get; set; } = "RabbitMQ";
}

public class RabbitMqOptions
{
    public const string SectionName = "RabbitMQ";

    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string QueueName { get; set; } = "notifications.inapp";
}

public class AzureServiceBusOptions
{
    public const string SectionName = "AzureServiceBus";

    public string ConnectionString { get; set; } = string.Empty;
    public string QueueName { get; set; } = "notifications-inapp";
}

public class MongoDbOptions
{
    public const string SectionName = "MongoDB";

    public string ConnectionString { get; set; } = "mongodb://localhost:27017";
    public string DatabaseName { get; set; } = "notification_inapp";
    public string CollectionName { get; set; } = "notifications";
}

public class InAppOptions
{
    public const string SectionName = "InApp";

    public string StoreProvider { get; set; } = "MongoDB";
    public string HubProvider { get; set; } = "SignalR";
}
