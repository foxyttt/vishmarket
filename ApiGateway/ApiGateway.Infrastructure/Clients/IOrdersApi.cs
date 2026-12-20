using ApiGateway.UseCases.CreateOrder;
using ApiGateway.UseCases.GetOrderStatus;
using ApiGateway.UseCases.GetOrders;
using Refit;

namespace ApiGateway.Infrastructure.Clients;

public interface IOrdersApi
{
    [Post("/api/orders/")]
    Task<CreateOrderResponse> CreateOrderAsync([Body] CreateOrderRequest request, CancellationToken cancellationToken = default);

    [Get("/api/orders/{userId}")]
    Task<GetOrdersResponse> GetOrdersAsync(Guid userId, CancellationToken cancellationToken = default);

    [Get("/api/orders/{orderId}/status")]
    Task<GetOrderStatusResponse> GetOrderStatusAsync(Guid orderId, CancellationToken cancellationToken = default);
}
