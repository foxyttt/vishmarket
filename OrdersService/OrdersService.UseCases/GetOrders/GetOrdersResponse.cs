using OrdersService.Models;

namespace OrdersService.UseCases.GetOrders;

public sealed record GetOrdersResponse(IReadOnlyList<OrderDto> Orders);

public sealed record OrderDto(
    Guid OrderId,
    Guid UserId,
    decimal Amount,
    OrderStatus Status,
    DateTimeOffset CreatedAt
);
