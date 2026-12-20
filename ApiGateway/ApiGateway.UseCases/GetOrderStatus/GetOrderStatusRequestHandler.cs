using ApiGateway.UseCases.Interfaces;

namespace ApiGateway.UseCases.GetOrderStatus;

public sealed class GetOrderStatusRequestHandler : IGetOrderStatusRequestHandler
{
    private readonly IOrdersClient _ordersClient;

    public GetOrderStatusRequestHandler(IOrdersClient ordersClient)
    {
        ArgumentNullException.ThrowIfNull(ordersClient);

        _ordersClient = ordersClient;
    }

    public async Task<GetOrderStatusResponse> HandleAsync(GetOrderStatusRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _ordersClient.GetOrderStatusAsync(request.OrderId, cancellationToken);

        return response;
    }
}
