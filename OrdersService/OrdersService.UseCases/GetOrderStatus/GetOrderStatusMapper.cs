using OrdersService.Models;

namespace OrdersService.UseCases.GetOrderStatus;

public static class GetOrderStatusMapper
{
    public static GetOrderStatusResponse ToResponse(Order order)
    {
        return new GetOrderStatusResponse(order.Id, order.Status);
    }
}
