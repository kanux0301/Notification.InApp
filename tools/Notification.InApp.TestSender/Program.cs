using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Notification.InApp.Application.Common.Messaging;
using RabbitMQ.Client;

Console.WriteLine("=== InApp Notification Test Sender ===");
Console.WriteLine("This tool publishes an in-app notification message to RabbitMQ.");
Console.WriteLine("Make sure the Worker service is running to process it.\n");

// Build configuration
var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

// Read RabbitMQ settings
var hostName = configuration["RabbitMQ:HostName"] ?? "localhost";
var port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672");
var userName = configuration["RabbitMQ:UserName"] ?? "guest";
var password = configuration["RabbitMQ:Password"] ?? "guest";
var queueName = configuration["RabbitMQ:QueueName"] ?? "notifications.inapp";

Console.WriteLine($"RabbitMQ: {hostName}:{port} | Queue: {queueName}\n");

// Get user ID
Console.Write("Enter user ID: ");
var userId = Console.ReadLine()?.Trim();

if (string.IsNullOrEmpty(userId))
{
    Console.WriteLine("User ID is required!");
    return;
}

// Get notification details
Console.Write("Enter notification title: ");
var title = Console.ReadLine()?.Trim() ?? "Test Notification";

Console.Write("Enter notification body (or press Enter for default): ");
var bodyInput = Console.ReadLine()?.Trim();
var body = string.IsNullOrEmpty(bodyInput)
    ? "This is a test in-app notification sent from the TestSender tool."
    : bodyInput;

Console.Write("Enter notification type (General/Info/Success/Warning/Error) [General]: ");
var typeInput = Console.ReadLine()?.Trim();
var type = string.IsNullOrEmpty(typeInput) ? "General" : typeInput;

Console.Write("Enter priority (0=Low, 1=Normal, 2=High, 3=Urgent) [1]: ");
var priorityInput = Console.ReadLine()?.Trim();
var priority = int.TryParse(priorityInput, out var p) ? p : 1;

Console.Write("Enter action URL (or press Enter to skip): ");
var actionUrl = Console.ReadLine()?.Trim();

// Create the message
var notificationId = Guid.NewGuid();
var message = new SendInAppMessage(
    NotificationId: notificationId,
    UserId: userId,
    Title: title,
    Body: body,
    Type: type,
    Priority: priority,
    ImageUrl: null,
    ActionUrl: string.IsNullOrEmpty(actionUrl) ? null : actionUrl,
    Metadata: new Dictionary<string, string>
    {
        { "source", "TestSender" },
        { "timestamp", DateTime.UtcNow.ToString("o") }
    },
    ExpiresAt: null);

var messageJson = JsonSerializer.Serialize(message, new JsonSerializerOptions { WriteIndented = true });

Console.WriteLine($"\nNotification ID: {notificationId}");
Console.WriteLine($"Message:\n{messageJson}\n");

// Publish to RabbitMQ
try
{
    var factory = new ConnectionFactory
    {
        HostName = hostName,
        Port = port,
        UserName = userName,
        Password = password
    };

    using var connection = await factory.CreateConnectionAsync();
    using var channel = await connection.CreateChannelAsync();

    await channel.QueueDeclareAsync(
        queue: queueName,
        durable: true,
        exclusive: false,
        autoDelete: false,
        arguments: null);

    var bodyBytes = Encoding.UTF8.GetBytes(messageJson);

    var properties = new BasicProperties
    {
        Persistent = true,
        ContentType = "application/json"
    };

    await channel.BasicPublishAsync(
        exchange: string.Empty,
        routingKey: queueName,
        mandatory: true,
        basicProperties: properties,
        body: bodyBytes);

    Console.WriteLine($"Message published to RabbitMQ queue '{queueName}' successfully!");
    Console.WriteLine("The Worker service will pick it up, store it, and push via SignalR.");
}
catch (Exception ex)
{
    Console.WriteLine($"Failed to publish message to RabbitMQ: {ex.Message}");
    Console.WriteLine("\nMake sure RabbitMQ is running. You can start it with:");
    Console.WriteLine("  cd deployment && docker-compose up -d rabbitmq");
}

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();
