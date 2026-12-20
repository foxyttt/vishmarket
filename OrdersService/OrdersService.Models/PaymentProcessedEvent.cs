namespace OrdersService.Models;

public sealed record PaymentProcessedEvent(
    Guid EventId,
    Guid OrderId,
    Guid PaymentId,
    PaymentStatus Status
);
