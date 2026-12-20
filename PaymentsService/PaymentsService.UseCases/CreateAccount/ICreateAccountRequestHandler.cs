namespace PaymentsService.UseCases.CreateAccount;

public interface ICreateAccountRequestHandler
{
    Task<CreateAccountResponse> HandleAsync(CreateAccountRequest request, CancellationToken cancellationToken = default);
}
