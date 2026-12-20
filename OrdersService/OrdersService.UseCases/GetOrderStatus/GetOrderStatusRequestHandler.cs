using OrdersService.UseCases.Interfaces;
using OrdersService.Models.Exceptions;

namespace OrdersService.UseCases.GetOrderStatus;

public sealed class GetOrderStatusRequestHandler(IOrderRepository orderRepository) : IGetOrderStatusRequestHandler
{
    public async Task<GetOrderStatusResponse> HandleAsync(GetOrderStatusRequest request, CancellationToken cancellationToken = default)
    {
        var order = await orderRepository.GetByIdAsync(request.OrderId, cancellationToken);

        if (order is null)
            throw new NotFoundException($"Order {request.OrderId} was not found.");

        return GetOrderStatusMapper.ToResponse(order);
    }
}
