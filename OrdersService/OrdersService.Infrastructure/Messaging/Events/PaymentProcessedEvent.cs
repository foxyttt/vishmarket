using OrdersService.Models;

namespace OrdersService.Infrastructure.Messaging.Events;

public sealed record PaymentProcessedEvent(
    Guid EventId,
    Guid OrderId,
    Guid PaymentId,
    PaymentStatus Status
);
