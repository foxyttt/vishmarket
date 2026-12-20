namespace PaymentsService.UseCases.Deposit;

public interface IDepositRequestHandler
{
    Task<DepositResponse> HandleAsync(DepositRequest request, CancellationToken cancellationToken = default);
}
