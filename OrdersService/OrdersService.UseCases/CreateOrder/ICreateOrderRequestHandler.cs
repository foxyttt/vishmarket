namespace OrdersService.UseCases.CreateOrder;

public interface ICreateOrderRequestHandler
{
    Task<CreateOrderResponse> HandleAsync(CreateOrderRequest request, CancellationToken cancellationToken = default);
}
