using System.Text.Json;
using Azure.Messaging.ServiceBus;
using NotificationService.Interfaces;
using NotificationService.Models;
using Shared.Contracts.Events;

namespace NotificationService.Consumers;

public class OrderCreatedConsumer : BackgroundService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<OrderCreatedConsumer> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    public OrderCreatedConsumer(
        IConfiguration configuration,
        ILogger<OrderCreatedConsumer> logger,
        IServiceScopeFactory scopeFactory)
    {
        _configuration = configuration;
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Notification Consumer Started...");

        var connectionString = _configuration["AzureServiceBus:ConnectionString"];
        var topicName = _configuration["AzureServiceBus:TopicName"];
        var subscriptionName = _configuration["AzureServiceBus:SubscriptionName"];

        await using var client = new ServiceBusClient(connectionString);

        var processor = client.CreateProcessor(topicName, subscriptionName);

        processor.ProcessMessageAsync += MessageHandler;
        processor.ProcessErrorAsync += ErrorHandler;

        await processor.StartProcessingAsync(stoppingToken);

        _logger.LogInformation("Azure Service Bus Processor Started.");

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task MessageHandler(ProcessMessageEventArgs args)
    {
        try
        {
            _logger.LogInformation("Notification message received.");

            string messageBody = args.Message.Body.ToString();

            var orderCreatedEvent = JsonSerializer.Deserialize<OrderCreatedEvent>(messageBody);

            if (orderCreatedEvent == null)
            {
                _logger.LogWarning("Unable to deserialize OrderCreatedEvent.");
                return;
            }

            using var scope = _scopeFactory.CreateScope();

            var repository = scope.ServiceProvider
                                  .GetRequiredService<INotificationRepository>();

            var notification = new Notification
            {
                OrderId = orderCreatedEvent.OrderId,
                Message = $"Order {orderCreatedEvent.OrderId} created successfully.",
                CreatedOn = DateTime.UtcNow
            };

            await repository.AddAsync(notification);
            await repository.SaveChangesAsync();

            await args.CompleteMessageAsync(args.Message);

            _logger.LogInformation(
                "Notification saved successfully for OrderId: {OrderId}",
                orderCreatedEvent.OrderId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while processing notification message.");
            throw;
        }
    }

    private Task ErrorHandler(ProcessErrorEventArgs args)
    {
        _logger.LogError(args.Exception, "Azure Service Bus Error");

        return Task.CompletedTask;
    }
}