namespace PaymentsService.Models;

public sealed class Payment
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid UserId { get; private set; }
    public decimal Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private Payment(Guid id, Guid orderId, Guid userId, decimal amount, PaymentStatus status, DateTimeOffset createdAt)
    {
        Id = id;
        OrderId = orderId;
        UserId = userId;
        Amount = amount;
        Status = status;
        CreatedAt = createdAt;
    }

    public static Payment Create(Guid orderId, Guid userId, decimal amount)
    {
        if (orderId == Guid.Empty)
            throw new ArgumentException("Order ID cannot be empty.", nameof(orderId));

        if (userId == Guid.Empty)
            throw new ArgumentException("User ID cannot be empty.", nameof(userId));

        if (amount <= 0)
            throw new ArgumentOutOfRangeException("Amount must be greater than zero.", nameof(amount));

        return new Payment(
            Guid.NewGuid(),
            orderId,
            userId,
            amount,
            PaymentStatus.Pending,
            DateTimeOffset.UtcNow
        );
    }

    public void MarkAsSucceeded()
    {
        EnsurePending();

        Status = PaymentStatus.Succeeded;
    }

    public void MarkAsFailed()
    {
        EnsurePending();

        Status = PaymentStatus.Failed;
    }

    private void EnsurePending()
    {
        if (Status != PaymentStatus.Pending)
            throw new InvalidOperationException("Only pending payments can change their status.");
    }
}
