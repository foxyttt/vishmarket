using ApiGateway.UseCases.CreateAccount;
using ApiGateway.UseCases.Deposit;
using ApiGateway.UseCases.GetBalance;
using ApiGateway.UseCases.Interfaces;

namespace ApiGateway.Infrastructure.Clients;

public sealed class PaymentsClient : IPaymentsClient
{
    private readonly IPaymentsApi _paymentsApi;

    public PaymentsClient(IPaymentsApi paymentsApi)
    {
        ArgumentNullException.ThrowIfNull(paymentsApi);

        _paymentsApi = paymentsApi;
    }

    public Task<CreateAccountResponse> CreateAccountAsync(CreateAccountRequest request, CancellationToken cancellationToken = default)
    {
        return _paymentsApi.CreateAccountAsync(request, cancellationToken);
    }

    public Task<DepositResponse> DepositAsync(DepositRequest request, CancellationToken cancellationToken = default)
    {
        return _paymentsApi.DepositAsync(request.UserId, request, cancellationToken);
    }

    public Task<GetBalanceResponse> GetBalanceAsync(GetBalanceRequest request, CancellationToken cancellationToken = default)
    {
        return _paymentsApi.GetBalanceAsync(request.UserId, cancellationToken);
    }
}
