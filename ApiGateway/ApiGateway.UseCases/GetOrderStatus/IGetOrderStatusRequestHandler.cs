namespace ApiGateway.UseCases.GetOrderStatus;

public interface IGetOrderStatusRequestHandler
{
    Task<GetOrderStatusResponse> HandleAsync(GetOrderStatusRequest request, CancellationToken cancellationToken = default);
}
