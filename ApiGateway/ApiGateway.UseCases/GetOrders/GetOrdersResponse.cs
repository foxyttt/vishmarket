namespace ApiGateway.UseCases.GetOrders;

public sealed record GetOrdersResponse(
    IReadOnlyList<OrderDto> Orders);

public sealed record OrderDto(
    Guid OrderId,
    Guid UserId,
    decimal Amount,
    string Status,
    DateTimeOffset CreatedAt
);
