using PaymentsService.Models;

namespace PaymentsService.UseCases.Interfaces;

public interface IAccountRepository
{
    Task<Account?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Account> CreateAsync(Account account, CancellationToken cancellationToken = default);
    Task<Account?> DepositAsync(Guid userId, decimal amount, CancellationToken cancellationToken = default);
}
