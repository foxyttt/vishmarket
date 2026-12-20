using PaymentsService.Models;
using PaymentsService.UseCases.Interfaces;

namespace PaymentsService.UseCases.Deposit;

public sealed class DepositRequestHandler : IDepositRequestHandler
{
    private readonly IAccountRepository _accountRepository;

    public DepositRequestHandler(IAccountRepository accountRepository)
    {
        ArgumentNullException.ThrowIfNull(accountRepository);

        _accountRepository = accountRepository;
    }

    public async Task<DepositResponse> HandleAsync(DepositRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.UserId == Guid.Empty)
            throw new ArgumentException("User ID cannot be empty.", nameof(request.UserId));

        var account = await _accountRepository.DepositAsync(request.UserId, request.Amount, cancellationToken);

        if (account is null)
            throw new InvalidOperationException("Account not found.");

        return DepositMapper.ToResponse(account);
    }
}
