namespace PaymentsService.UseCases.Deposit;

public sealed record DepositResponse(
    Guid AccountId,
    Guid UserId,
    decimal Balance
);
