using OrdersService.Models;

namespace OrdersService.UseCases.GetOrders;

public static class GetOrdersMapper
{
    public static GetOrdersResponse ToResponse(IReadOnlyList<Order> orders)
    {
        return new GetOrdersResponse(
            orders.Select(order => new OrderDto(
                order.Id,
                order.UserId,
                order.Amount,
                order.Status,
                order.CreatedAt)
            ).ToList()
        );
    }
}
