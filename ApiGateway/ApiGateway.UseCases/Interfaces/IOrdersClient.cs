using ApiGateway.UseCases.CreateOrder;
using ApiGateway.UseCases.GetOrderStatus;
using ApiGateway.UseCases.GetOrders;

namespace ApiGateway.UseCases.Interfaces;

public interface IOrdersClient
{
    Task<CreateOrderResponse> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default);

    Task<GetOrdersResponse> GetOrdersAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<GetOrderStatusResponse> GetOrderStatusAsync(Guid orderId, CancellationToken cancellationToken = default);
}
