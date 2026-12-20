using OrdersService.Models;

namespace OrdersService.UseCases.ProcessPaymentResult;

public sealed record ProcessPaymentResultRequest(Guid OrderId, PaymentStatus Status);
