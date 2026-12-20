using OrdersService.UseCases.Interfaces;

namespace OrdersService.UseCases.GetOrders;

public sealed class GetOrdersRequestHandler : IGetOrdersRequestHandler
{
    private readonly IOrderRepository _orderRepository;

    public GetOrdersRequestHandler(IOrderRepository orderRepository)
    {
        ArgumentNullException.ThrowIfNull(orderRepository);

        _orderRepository = orderRepository;
    }

    public async Task<GetOrdersResponse> HandleAsync(GetOrdersRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var orders = await _orderRepository.GetByUserIdAsync(request.UserId, cancellationToken);

        return GetOrdersMapper.ToResponse(orders);
    }
}
