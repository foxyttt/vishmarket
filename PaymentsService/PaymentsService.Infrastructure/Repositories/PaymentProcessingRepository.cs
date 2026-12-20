using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PaymentsService.Infrastructure.Persistence;
using PaymentsService.Models;
using PaymentsService.UseCases.Interfaces;

namespace PaymentsService.Infrastructure.Repositories;

public sealed class PaymentProcessingRepository : IPaymentProcessingRepository
{
    private readonly PaymentsDbContext _dbContext;

    public PaymentProcessingRepository(PaymentsDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        _dbContext = dbContext;
    }

    public async Task<Payment> ProcessAsync(Guid eventId, Guid orderId, Guid userId, decimal amount, CancellationToken cancellationToken = default)
    {
        if (eventId == Guid.Empty)
            throw new ArgumentException("Event ID cannot be empty.", nameof(eventId));

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        var inboxInserted = await _dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"""
            INSERT INTO "InboxMessages" ("EventId", "ProcessedAt")
            VALUES ({eventId}, {DateTimeOffset.UtcNow})
            ON CONFLICT ("EventId") DO NOTHING
            """,
            cancellationToken);

        if (inboxInserted == 0)
        {
            var processedPayment = await _dbContext.Payments
                .AsNoTracking()
                .FirstOrDefaultAsync(payment => payment.OrderId == orderId, cancellationToken);

            if (processedPayment is null)
                throw new InvalidOperationException("Inbox message exists, but its payment was not found.");

            await transaction.CommitAsync(cancellationToken);

            return processedPayment;
        }

        var existingPayment = await _dbContext.Payments
            .AsNoTracking()
            .FirstOrDefaultAsync(payment => payment.OrderId == orderId, cancellationToken);

        if (existingPayment is not null)
        {
            await transaction.CommitAsync(cancellationToken);

            return existingPayment;
        }
        
        var account = await _dbContext.Accounts
            .FromSqlInterpolated(
                $"""
                SELECT * FROM "Accounts"
                WHERE "UserId" = {userId}
                FOR UPDATE
                """)
            .FirstOrDefaultAsync(cancellationToken);

        var payment = Payment.Create(orderId, userId, amount);

        if (account is null || !account.TryDebit(amount))
        {
            payment.MarkAsFailed();
        }
        else
        {
            payment.MarkAsSucceeded();
        }

        await _dbContext.Payments.AddAsync(payment, cancellationToken);

        var resultEvent = new PaymentProcessedEvent(
            Guid.NewGuid(),
            payment.OrderId,
            payment.Id,
            payment.Status
        );

        var outboxMessage = OutboxMessage.Create(nameof(PaymentProcessedEvent), JsonSerializer.Serialize(resultEvent));

        await _dbContext.OutboxMessages.AddAsync(outboxMessage, cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return payment;
    }
}
