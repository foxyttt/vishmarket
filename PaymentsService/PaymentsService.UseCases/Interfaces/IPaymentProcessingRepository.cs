using PaymentsService.Models;

namespace PaymentsService.UseCases.Interfaces;

public interface IPaymentProcessingRepository
{
    Task<Payment> ProcessAsync(
        Guid eventId,
        Guid orderId,
        Guid userId,
        decimal amount,
        CancellationToken cancellationToken = default
    );
}
