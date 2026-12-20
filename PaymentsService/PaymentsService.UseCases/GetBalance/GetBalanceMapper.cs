namespace PaymentsService.UseCases.GetBalance;

public static class GetBalanceMapper
{
    public static GetBalanceResponse ToResponse(Guid accountId, decimal balance)
    {
        return new GetBalanceResponse(accountId, balance);
    }
}
