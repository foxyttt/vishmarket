namespace ApiGateway.UseCases.GetOrderStatus;

public sealed record GetOrderStatusResponse(Guid OrderId, string Status);
