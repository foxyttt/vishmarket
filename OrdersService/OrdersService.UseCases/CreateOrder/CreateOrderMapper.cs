using OrdersService.Models;

namespace OrdersService.UseCases.CreateOrder;

public static class CreateOrderMapper
{
    public static CreateOrderResponse ToResponse(Order order)
    {
        return new CreateOrderResponse(
            order.Id,
            order.UserId,
            order.Amount,
            order.Status,
            order.CreatedAt
        );
    }
}
