namespace PaymentsService.UseCases.CreateAccount;

public sealed record CreateAccountResponse
(
    Guid AccountId,
    Guid UserId,
    decimal balance,
    DateTimeOffset CreatedAt
);
