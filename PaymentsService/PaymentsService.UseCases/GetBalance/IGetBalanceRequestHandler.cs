namespace PaymentsService.UseCases.GetBalance;

public interface IGetBalanceRequestHandler
{
    Task<GetBalanceResponse> HandleAsync(GetBalanceRequest request, CancellationToken cancellationToken = default);
}
