using ApiGateway.UseCases.CreateAccount;
using ApiGateway.UseCases.Deposit;
using ApiGateway.UseCases.GetBalance;
using Refit;

namespace ApiGateway.Infrastructure.Clients;

public interface IPaymentsApi
{
    [Post("/api/payments/accounts")]
    Task<CreateAccountResponse> CreateAccountAsync([Body] CreateAccountRequest request, CancellationToken cancellationToken = default);

    [Post("/api/payments/accounts/{userId}/deposit")]
    Task<DepositResponse> DepositAsync(Guid userId, [Body] DepositRequest request, CancellationToken cancellationToken = default);

    [Get("/api/payments/accounts/{userId}/balance")]
    Task<GetBalanceResponse> GetBalanceAsync(Guid userId, CancellationToken cancellationToken = default);
}
