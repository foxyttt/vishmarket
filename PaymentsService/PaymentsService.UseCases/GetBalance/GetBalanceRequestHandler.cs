using PaymentsService.UseCases.Interfaces;
using PaymentsService.UseCases.Exceptions;

namespace PaymentsService.UseCases.GetBalance;

public sealed class GetBalanceRequestHandler : IGetBalanceRequestHandler
{
    private readonly IAccountRepository _accountRepository;

    public GetBalanceRequestHandler(IAccountRepository accountRepository)
    {
        ArgumentNullException.ThrowIfNull(accountRepository);

        _accountRepository = accountRepository;
    }

    public async Task<GetBalanceResponse> HandleAsync(GetBalanceRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.UserId == Guid.Empty)
            throw new ValidationException("User ID cannot be empty.");

        var account = await _accountRepository.GetByUserIdAsync(request.UserId, cancellationToken);

        if (account is null)
            throw new NotFoundException("Account not found.");

        return GetBalanceMapper.ToResponse(account.Id, account.Balance);
    }
}
