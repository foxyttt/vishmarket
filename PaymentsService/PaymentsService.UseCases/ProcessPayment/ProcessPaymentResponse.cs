using PaymentsService.Models;

namespace PaymentsService.UseCases.ProcessPayment;

public sealed record ProcessPaymentResponse
(
    Guid PaymentId,
    Guid OrderId,
    PaymentStatus Status
);
