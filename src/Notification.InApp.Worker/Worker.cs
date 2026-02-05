using Notification.InApp.Application.Commands;
using Notification.InApp.Application.Common.Messaging;

namespace Notification.InApp.Worker;

public class Worker : BackgroundService
{
    private readonly IMessageConsumer _messageConsumer;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<Worker> _logger;

    public Worker(
        IMessageConsumer messageConsumer,
        IServiceScopeFactory scopeFactory,
        ILogger<Worker> logger)
    {
        _messageConsumer = messageConsumer;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("InApp Notification Worker starting...");

        await _messageConsumer.StartAsync(async (message, cancellationToken) =>
        {
            using var scope = _scopeFactory.CreateScope();
            var command = scope.ServiceProvider.GetRequiredService<SendInAppCommand>();
            await command.ExecuteAsync(message, cancellationToken);
        }, stoppingToken);

        _logger.LogInformation("InApp Notification Worker started. Waiting for messages...");

        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("InApp Notification Worker stopping...");
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("InApp Notification Worker stopped");
        await _messageConsumer.StopAsync(cancellationToken);
        await base.StopAsync(cancellationToken);
    }
}
