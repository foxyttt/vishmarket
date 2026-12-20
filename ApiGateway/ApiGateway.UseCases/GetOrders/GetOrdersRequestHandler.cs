using ApiGateway.UseCases.Interfaces;

namespace ApiGateway.UseCases.GetOrders;

public sealed class GetOrdersRequestHandler : IGetOrdersRequestHandler
{
    private readonly IOrdersClient _ordersClient;

    public GetOrdersRequestHandler(IOrdersClient ordersClient)
    {
        ArgumentNullException.ThrowIfNull(ordersClient);

        _ordersClient = ordersClient;
    }

    public async Task<GetOrdersResponse> HandleAsync(GetOrdersRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _ordersClient.GetOrdersAsync(request.UserId, cancellationToken);

        return response;
    }
}
