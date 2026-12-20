namespace ApiGateway.UseCases.Deposit;

public sealed record DepositRequest(Guid UserId, decimal Amount);
