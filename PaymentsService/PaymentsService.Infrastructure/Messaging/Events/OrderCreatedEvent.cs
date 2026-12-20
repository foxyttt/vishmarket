namespace PaymentsService.Infrastructure.Messaging.Events;

public sealed record OrderCreatedEvent
(
    Guid EventId,
    Guid OrderId,
    Guid UserId,
    decimal Amount
);
