namespace ApiGateway.UseCases.CreateAccount;

public sealed record CreateAccountResponse(
    Guid AccountId,
    Guid UserId,
    decimal Balance,
    DateTimeOffset CreatedAt
);
