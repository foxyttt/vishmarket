using ApiGateway.UseCases.Interfaces;

namespace ApiGateway.UseCases.CreateOrder;

public sealed class CreateOrderRequestHandler : ICreateOrderRequestHandler
{
    private readonly IOrdersClient _ordersClient;

    public CreateOrderRequestHandler(IOrdersClient ordersClient)
    {
        ArgumentNullException.ThrowIfNull(ordersClient);

        _ordersClient = ordersClient;
    }

    public async Task<CreateOrderResponse> HandleAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _ordersClient.CreateOrderAsync(request, cancellationToken);

        return response;
    }
}
