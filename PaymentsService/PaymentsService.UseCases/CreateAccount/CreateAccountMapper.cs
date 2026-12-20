using PaymentsService.Models;

namespace PaymentsService.UseCases.CreateAccount;

public static class CreateAccountMapper
{
    public static CreateAccountResponse ToResponse(Account account)
    {
        ArgumentNullException.ThrowIfNull(account);

        return new CreateAccountResponse(
            account.Id,
            account.UserId,
            account.Balance,
            account.CreatedAt
        );
    }
}
