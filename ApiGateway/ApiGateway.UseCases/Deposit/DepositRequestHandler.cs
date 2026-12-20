using ApiGateway.UseCases.Interfaces;

namespace ApiGateway.UseCases.Deposit;

public sealed class DepositRequestHandler : IDepositRequestHandler
{
    private readonly IPaymentsClient _paymentsClient;

    public DepositRequestHandler(IPaymentsClient paymentsClient)
    {
        ArgumentNullException.ThrowIfNull(paymentsClient);

        _paymentsClient = paymentsClient;
    }

    public async Task<DepositResponse> HandleAsync(DepositRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _paymentsClient.DepositAsync(request, cancellationToken);

        return response;
    }
}
