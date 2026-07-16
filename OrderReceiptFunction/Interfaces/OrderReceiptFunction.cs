using Shared.Contracts;
using Shared.Contracts.Events;

namespace OrderReceiptFunction.Interfaces;

public interface IPdfService
{
    byte[] GenerateOrderReceipt(OrderCreatedEvent order);
}