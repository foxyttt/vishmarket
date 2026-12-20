
using OrdersService.Models;

namespace OrdersService.UseCases.Interfaces;

public interface IOrderRepository
{
    Task<Order> CreateAsync(Order order, OutboxMessage outboxMessage, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Order>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<Order?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken = default);

    Task UpdateAsync(Order order, CancellationToken cancellationToken = default);
}
