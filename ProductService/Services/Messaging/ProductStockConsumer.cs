using Azure.Messaging.ServiceBus;
using ProductService.Interfaces;
using Shared.Contracts.Events;
using System.Text.Json;

namespace ProductService.Services.Messaging;

public class ProductStockConsumer : BackgroundService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<ProductStockConsumer> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    public ProductStockConsumer(
        IConfiguration configuration,
        ILogger<ProductStockConsumer> logger, IServiceScopeFactory scopeFactory)
    {
        _configuration = configuration;
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Product Stock Consumer Started...");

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
            _logger.LogInformation("Message Received.");

            string messageBody = args.Message.Body.ToString();

            var orderCreatedEvent = JsonSerializer.Deserialize<OrderCreatedEvent>(messageBody);

            if (orderCreatedEvent == null)
            {
                _logger.LogWarning("Unable to deserialize OrderCreatedEvent.");

                return;
            }

            _logger.LogInformation(
                "Reducing stock for ProductId: {ProductId}, Quantity: {Quantity}",
                orderCreatedEvent.ProductId,
                orderCreatedEvent.Quantity);

            using var scope = _scopeFactory.CreateScope(); //IMP

            var productService = scope.ServiceProvider.GetRequiredService<IProductService>();
            await productService.ReduceStockAsync(
                orderCreatedEvent.ProductId,
                orderCreatedEvent.Quantity);

            await args.CompleteMessageAsync(args.Message);

            _logger.LogInformation("Message Processed Successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while processing message.");

            throw;
        }
    }

    private Task ErrorHandler(ProcessErrorEventArgs args)
    {
        _logger.LogError(args.Exception, "Azure Service Bus Error");

        return Task.CompletedTask;
    }
}