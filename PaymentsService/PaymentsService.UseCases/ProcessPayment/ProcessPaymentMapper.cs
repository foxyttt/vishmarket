using PaymentsService.Models;

namespace PaymentsService.UseCases.ProcessPayment;

public static class ProcessPaymentMapper
{
    public static ProcessPaymentResponse ToResponse(Payment payment)
    {
        ArgumentNullException.ThrowIfNull(payment);

        return new ProcessPaymentResponse(
            payment.Id,
            payment.OrderId,
            payment.Status
        );
    }
}
