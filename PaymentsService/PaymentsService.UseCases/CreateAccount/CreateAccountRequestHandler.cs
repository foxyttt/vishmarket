using PaymentsService.Models;
using PaymentsService.UseCases.Interfaces;
using PaymentsService.UseCases.Exceptions;

namespace PaymentsService.UseCases.CreateAccount;

public sealed class CreateAccountRequestHandler : ICreateAccountRequestHandler
{
    private readonly IAccountRepository _accountRepository;

    public CreateAccountRequestHandler(IAccountRepository accountRepository)
    {
        ArgumentNullException.ThrowIfNull(accountRepository);

        _accountRepository = accountRepository;
    }

    public async Task<CreateAccountResponse> HandleAsync(CreateAccountRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.UserId == Guid.Empty)
            throw new ValidationException("User ID cannot be empty.");

        var existing = await _accountRepository.GetByUserIdAsync(request.UserId, cancellationToken);
        if (existing is not null)
            throw new ConflictException("Account already exists for this user.");

        var account = Account.Create(request.UserId);
        var response = await _accountRepository.CreateAsync(account, cancellationToken);

        return CreateAccountMapper.ToResponse(response);
    }
}
