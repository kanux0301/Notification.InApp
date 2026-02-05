namespace Notification.InApp.Application.Common.Messaging;

public interface IMessageConsumer
{
    Task StartAsync(Func<SendInAppMessage, CancellationToken, Task> handler, CancellationToken cancellationToken);
    Task StopAsync(CancellationToken cancellationToken);
}
