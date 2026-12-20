using PaymentsService.Models;

namespace PaymentsService.UseCases.Deposit;

public static class DepositMapper
{
    public static DepositResponse ToResponse(Account account)
    {
        ArgumentNullException.ThrowIfNull(account);

        return new DepositResponse(
            account.Id,
            account.UserId,
            account.Balance
        );
    }
}
