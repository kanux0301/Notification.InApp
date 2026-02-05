using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Notification.InApp.Application.Commands;
using Notification.InApp.Application.Common.Messaging;
using Notification.InApp.Application.Queries;
using Notification.InApp.Domain.Services;
using Notification.InApp.Infrastructure.Configuration;
using Notification.InApp.Infrastructure.Hubs;
using Notification.InApp.Infrastructure.Messaging;
using Notification.InApp.Infrastructure.Persistence;

namespace Notification.InApp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<MessagingOptions>(
            configuration.GetSection(MessagingOptions.SectionName));

        services.Configure<InAppOptions>(
            configuration.GetSection(InAppOptions.SectionName));

        services.AddScoped<SendInAppCommand>();
        services.AddScoped<GetUserNotificationsQuery>();
        services.AddScoped<GetUnreadCountQuery>();

        services.AddMessaging(configuration);
        services.AddNotificationStore(configuration);
        services.AddNotificationHub(configuration);

        return services;
    }

    private static IServiceCollection AddMessaging(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var messagingProvider = configuration
            .GetSection(MessagingOptions.SectionName)
            .GetValue<string>("Provider") ?? "RabbitMQ";

        switch (messagingProvider.ToLowerInvariant())
        {
            case "azureservicebus":
                services.Configure<AzureServiceBusOptions>(
                    configuration.GetSection(AzureServiceBusOptions.SectionName));
                services.AddSingleton<IMessageConsumer, AzureServiceBusConsumer>();
                break;

            case "rabbitmq":
            default:
                services.Configure<RabbitMqOptions>(
                    configuration.GetSection(RabbitMqOptions.SectionName));
                services.AddSingleton<IMessageConsumer, RabbitMqConsumer>();
                break;
        }

        return services;
    }

    private static IServiceCollection AddNotificationStore(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var storeProvider = configuration
            .GetSection(InAppOptions.SectionName)
            .GetValue<string>("StoreProvider") ?? "MongoDB";

        switch (storeProvider.ToLowerInvariant())
        {
            case "console":
                services.AddSingleton<INotificationStore, ConsoleNotificationStore>();
                break;

            case "mongodb":
            default:
                services.Configure<MongoDbOptions>(
                    configuration.GetSection(MongoDbOptions.SectionName));
                services.AddSingleton<INotificationStore, MongoDbNotificationStore>();
                break;
        }

        return services;
    }

    private static IServiceCollection AddNotificationHub(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var hubProvider = configuration
            .GetSection(InAppOptions.SectionName)
            .GetValue<string>("HubProvider") ?? "SignalR";

        switch (hubProvider.ToLowerInvariant())
        {
            case "console":
                services.AddSingleton<INotificationHub, ConsoleNotificationHubService>();
                break;

            case "signalr":
            default:
                services.AddSingleton<INotificationHub, SignalRNotificationHubService>();
                break;
        }

        return services;
    }
}
