namespace PaymentsService.UseCases.ProcessPayment;

public sealed record ProcessPaymentRequest
(
    Guid EventId,
    Guid OrderId,
    Guid UserId,
    decimal Amount
);
