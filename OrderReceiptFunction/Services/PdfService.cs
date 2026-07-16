using OrderReceiptFunction.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Shared.Contracts;
using Shared.Contracts.Events;

namespace OrderReceiptFunction.Services;

public class PdfService : IPdfService
{
    public byte[] GenerateOrderReceipt(OrderCreatedEvent order)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(30);

                page.Header()
                    .Text("SHOPPING RECEIPT")
                    .SemiBold()
                    .FontSize(20);

                page.Content()
                    .PaddingVertical(20)
                    .Column(column =>
                    {
                        column.Spacing(10);

                        column.Item().Text($"Order Id : {order.OrderId}");

                        column.Item().Text($"Product Id : {order.ProductId}");

                        column.Item().Text($"Quantity : {order.Quantity}");

                        column.Item().Text($"Created On : {order.CreatedAt:dd-MMM-yyyy}");

                        column.Item().Text("Status : Order Received");
                    });

                page.Footer()
                    .AlignCenter()
                    .Text("Thank You For Shopping");
            });
        })
        .GeneratePdf();
    }
}