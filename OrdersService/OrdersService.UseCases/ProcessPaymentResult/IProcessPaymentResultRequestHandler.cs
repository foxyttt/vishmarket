namespace OrdersService.UseCases.ProcessPaymentResult;

public interface IProcessPaymentResultRequestHandler
{
    Task<ProcessPaymentResultResponse> HandleAsync(ProcessPaymentResultRequest request, CancellationToken cancellationToken = default);
}
