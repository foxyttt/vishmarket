using System.Text.Json;
using OrdersService.Models;
using OrdersService.UseCases.Interfaces;

namespace OrdersService.UseCases.CreateOrder;

public sealed class CreateOrderRequestHandler : ICreateOrderRequestHandler
{
    private readonly IOrderRepository _orderRepository;

    public CreateOrderRequestHandler(IOrderRepository orderRepository)
    {
        ArgumentNullException.ThrowIfNull(orderRepository);

        _orderRepository = orderRepository;
    }

    public async Task<CreateOrderResponse> HandleAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var order = Order.Create(request.UserId, request.Amount);

        var orderCreatedEvent = new OrderCreatedEvent(
            Guid.NewGuid(),
            order.Id,
            order.UserId,
            order.Amount
        );

        var outboxMessage = OutboxMessage.Create(nameof(OrderCreatedEvent), JsonSerializer.Serialize(orderCreatedEvent));

        await _orderRepository.CreateAsync(order, outboxMessage, cancellationToken);

        return CreateOrderMapper.ToResponse(order);
    }
}
