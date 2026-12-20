using ApiGateway.UseCases.CreateAccount;
using ApiGateway.UseCases.Deposit;
using ApiGateway.UseCases.GetBalance;

namespace ApiGateway.UseCases.Interfaces;

public interface IPaymentsClient
{
    Task<CreateAccountResponse> CreateAccountAsync(CreateAccountRequest request, CancellationToken cancellationToken = default);

    Task<DepositResponse> DepositAsync(DepositRequest request, CancellationToken cancellationToken = default);

    Task<GetBalanceResponse> GetBalanceAsync(GetBalanceRequest request, CancellationToken cancellationToken = default);
}
