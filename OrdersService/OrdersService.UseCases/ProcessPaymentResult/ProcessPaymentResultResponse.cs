using OrdersService.Models;

namespace OrdersService.UseCases.ProcessPaymentResult;

public sealed record ProcessPaymentResultResponse(Guid OrderId, OrderStatus Status);
