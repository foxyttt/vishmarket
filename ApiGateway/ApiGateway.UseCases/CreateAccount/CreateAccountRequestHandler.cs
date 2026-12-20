using ApiGateway.UseCases.Interfaces;

namespace ApiGateway.UseCases.CreateAccount;

public sealed class CreateAccountRequestHandler : ICreateAccountRequestHandler
{
    private readonly IPaymentsClient _paymentsClient;

    public CreateAccountRequestHandler(IPaymentsClient paymentsClient)
    {
        ArgumentNullException.ThrowIfNull(paymentsClient);

        _paymentsClient = paymentsClient;
    }

    public async Task<CreateAccountResponse> HandleAsync(CreateAccountRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _paymentsClient.CreateAccountAsync(request, cancellationToken);

        return response;
    }
}
