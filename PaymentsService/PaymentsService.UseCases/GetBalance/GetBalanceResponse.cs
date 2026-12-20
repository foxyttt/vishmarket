namespace PaymentsService.UseCases.GetBalance;

public sealed record GetBalanceResponse
(
    Guid AccountId,
    decimal Balance
);
