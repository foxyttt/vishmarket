using ApiGateway.UseCases.CreateOrder;
using ApiGateway.UseCases.GetOrderStatus;
using ApiGateway.UseCases.GetOrders;
using ApiGateway.UseCases.Interfaces;

namespace ApiGateway.Infrastructure.Clients;

public sealed class OrdersClient : IOrdersClient
{
    private readonly IOrdersApi _ordersApi;

    public OrdersClient(IOrdersApi ordersApi)
    {
        ArgumentNullException.ThrowIfNull(ordersApi);

        _ordersApi = ordersApi;
    }

    public Task<CreateOrderResponse> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        return _ordersApi.CreateOrderAsync(request, cancellationToken);
    }

    public Task<GetOrdersResponse> GetOrdersAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return _ordersApi.GetOrdersAsync(userId, cancellationToken);
    }

    public Task<GetOrderStatusResponse> GetOrderStatusAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return _ordersApi.GetOrderStatusAsync(orderId, cancellationToken);
    }
}
