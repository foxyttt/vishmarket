namespace PaymentsService.Models;

public sealed class Account
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public decimal Balance { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private Account(Guid id, Guid userId, decimal balance, DateTimeOffset createdAt)
    {
        Id = id;
        UserId = userId;
        Balance = balance;
        CreatedAt = createdAt;
    }

    public static Account Create(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId cannot be empty.", nameof(userId));

        return new Account(Guid.NewGuid(), userId, 0m, DateTimeOffset.UtcNow);
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");

        Balance += amount;
    }

    public bool TryDebit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");

        if (Balance < amount)
            return false;

        Balance -= amount;
        return true;
    }
}
