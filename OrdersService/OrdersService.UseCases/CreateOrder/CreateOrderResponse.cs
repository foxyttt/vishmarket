using OrdersService.Models;

namespace OrdersService.UseCases.CreateOrder;

public sealed record CreateOrderResponse(
    Guid OrderId,
    Guid UserId,
    decimal Amount,
    OrderStatus Status,
    DateTimeOffset CreatedAt
);
