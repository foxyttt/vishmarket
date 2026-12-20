using OrdersService.Models.Exceptions;

namespace OrdersService.Models;

public sealed class Order
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public decimal Amount { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private Order(Guid id, Guid userId, decimal amount, OrderStatus status, DateTimeOffset createdAt)
    {
        Id = id;
        UserId = userId;
        Amount = amount;
        Status = status;
        CreatedAt = createdAt;
    }

    public static Order Create(Guid userId, decimal amount)
    {
        if (userId == Guid.Empty)
            throw new ValidationException("User ID cannot be empty.");

        if (amount <= 0)
            throw new ValidationException("Amount must be greater than zero.");

        return new Order(Guid.NewGuid(), userId, amount, OrderStatus.Pending, DateTimeOffset.UtcNow);
    }

    public void MarkAsPaid()
    {
        Status = OrderStatus.Paid;
    }

    public void MarkAsFailed()
    {
        Status = OrderStatus.Failed;
    }
}
