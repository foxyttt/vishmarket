namespace ApiGateway.UseCases.CreateOrder;

public sealed record CreateOrderResponse(
    Guid OrderId,
    Guid UserId,
    decimal Amount,
    string Status,
    DateTimeOffset CreatedAt
);
