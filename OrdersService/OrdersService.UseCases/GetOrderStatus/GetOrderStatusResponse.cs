using OrdersService.Models;

namespace OrdersService.UseCases.GetOrderStatus;

public sealed record GetOrderStatusResponse(Guid OrderId, OrderStatus Status);
