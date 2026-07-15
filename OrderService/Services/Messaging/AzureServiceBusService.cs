using Azure.Messaging.ServiceBus;
using Shared.Contracts.Events;
using System.Text.Json;

namespace OrderService.Services.Messaging;

public class AzureServiceBusService
{
    private readonly IConfiguration _configuration;

    public AzureServiceBusService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task PublishOrderCreatedEventAsync(OrderCreatedEvent orderCreatedEvent)
    {
        var connectionString = _configuration["AzureServiceBus:ConnectionString"];
        var topicName = _configuration["AzureServiceBus:TopicName"];

        await using var client = new ServiceBusClient(connectionString);

        ServiceBusSender sender = client.CreateSender(topicName);

        string message = JsonSerializer.Serialize(orderCreatedEvent);

        ServiceBusMessage serviceBusMessage = new ServiceBusMessage(message);

        await sender.SendMessageAsync(serviceBusMessage);
    }
}