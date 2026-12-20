namespace OrdersService.UseCases.GetOrders;

public interface IGetOrdersRequestHandler
{
    Task<GetOrdersResponse> HandleAsync(GetOrdersRequest request, CancellationToken cancellationToken = default);
}
