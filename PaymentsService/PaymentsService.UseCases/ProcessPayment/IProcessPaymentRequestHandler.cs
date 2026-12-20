namespace PaymentsService.UseCases.ProcessPayment;

public interface IProcessPaymentRequestHandler
{
    Task<ProcessPaymentResponse> HandleAsync(ProcessPaymentRequest request, CancellationToken cancellationToken = default);
}
