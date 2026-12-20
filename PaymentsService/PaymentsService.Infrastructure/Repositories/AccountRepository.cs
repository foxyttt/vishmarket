using Microsoft.EntityFrameworkCore;
using PaymentsService.Infrastructure.Persistence;
using PaymentsService.Models;
using PaymentsService.UseCases.Interfaces;

namespace PaymentsService.Infrastructure.Repositories;

public sealed class AccountRepository : IAccountRepository
{
    private readonly PaymentsDbContext _dbContext;

    public AccountRepository(PaymentsDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        _dbContext = dbContext;
    }

    public async Task<Account?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Accounts.AsNoTracking().FirstOrDefaultAsync(account => account.UserId == userId, cancellationToken);
    }

    public async Task<Account> CreateAsync(Account account, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(account);

        await _dbContext.Accounts.AddAsync(account, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return account;
    }

    public async Task<Account?> DepositAsync(Guid userId, decimal amount, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        var account = await _dbContext.Accounts
            .FromSqlInterpolated( $"SELECT * FROM \"Accounts\" WHERE \"UserId\" = {userId} FOR UPDATE")
            .FirstOrDefaultAsync(cancellationToken);

        if (account is null)
            return null;

        account.Deposit(amount);

        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return account;
    }
}
