using ApiGateway.UseCases.Interfaces;

namespace ApiGateway.UseCases.GetBalance;

public sealed class GetBalanceRequestHandler : IGetBalanceRequestHandler
{
    private readonly IPaymentsClient _paymentsClient;

    public GetBalanceRequestHandler(IPaymentsClient paymentsClient)
    {
        ArgumentNullException.ThrowIfNull(paymentsClient);

        _paymentsClient = paymentsClient;
    }

    public async Task<GetBalanceResponse> HandleAsync(GetBalanceRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _paymentsClient.GetBalanceAsync(request, cancellationToken);

        return response;
    }
}
