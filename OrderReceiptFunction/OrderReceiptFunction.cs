using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using OrderReceiptFunction.Interfaces;
using Shared.Contracts;
using Shared.Contracts.Events;

namespace OrderReceiptFunction;

public class OrderReceiptFunction
{
    private readonly ILogger<OrderReceiptFunction> _logger;
    private readonly IPdfService _pdfService;
    private readonly IBlobStorageService _blobStorageService;
    public OrderReceiptFunction(ILogger<OrderReceiptFunction> logger, IPdfService pdfService,
        IBlobStorageService blobStorageService)
    {
        _logger = logger;
        _pdfService = pdfService;
        _blobStorageService = blobStorageService;
    }

    [Function("OrderReceiptFunction")]
    public async Task Run(
        [ServiceBusTrigger(
            "shopping-orders",
            "receipt-generator",
            Connection = "ServiceBusConnection")]
        OrderCreatedEvent order)
    {
        _logger.LogInformation("==================================");
        _logger.LogInformation("Order Event Received");
        _logger.LogInformation("Order Id   : {OrderId}", order.OrderId);
        _logger.LogInformation("Product Id : {ProductId}", order.ProductId);
        _logger.LogInformation("Quantity   : {Quantity}", order.Quantity);
        _logger.LogInformation("Created At : {CreatedAt}", order.CreatedAt);
        _logger.LogInformation("==================================");
        var pdfBytes = _pdfService.GenerateOrderReceipt(order);

        var fileName = $"Receipt_{order.OrderId}.pdf";

        var blobUrl = await _blobStorageService.UploadAsync(pdfBytes, fileName);

        _logger.LogInformation("PDF Uploaded Successfully");

        _logger.LogInformation("Blob URL : {BlobUrl}", blobUrl);
    }
}