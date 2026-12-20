using PaymentsService.UseCases.Interfaces;

namespace PaymentsService.UseCases.ProcessPayment;

public sealed class ProcessPaymentRequestHandler : IProcessPaymentRequestHandler
{
    private readonly IPaymentProcessingRepository _paymentProcessingRepository;

    public ProcessPaymentRequestHandler(
        IPaymentProcessingRepository paymentProcessingRepository)
    {
        ArgumentNullException.ThrowIfNull(paymentProcessingRepository);

        _paymentProcessingRepository = paymentProcessingRepository;
    }

    public async Task<ProcessPaymentResponse> HandleAsync(ProcessPaymentRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var payment = await _paymentProcessingRepository.ProcessAsync(
            request.EventId,
            request.OrderId,
            request.UserId,
            request.Amount,
            cancellationToken
        );

        return ProcessPaymentMapper.ToResponse(payment);
    }
}
