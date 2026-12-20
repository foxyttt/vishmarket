namespace ApiGateway.UseCases.CreateOrder;

public sealed record CreateOrderRequest(Guid UserId, decimal Amount);
