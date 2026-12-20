using OrdersService.Models;
using OrdersService.UseCases.Interfaces;

namespace OrdersService.UseCases.ProcessPaymentResult;

public sealed class ProcessPaymentResultRequestHandler : IProcessPaymentResultRequestHandler
{
    private readonly IOrderRepository _orderRepository;

    public ProcessPaymentResultRequestHandler(IOrderRepository orderRepository)
    {
        ArgumentNullException.ThrowIfNull(orderRepository);

        _orderRepository = orderRepository;
    }

    public async Task<ProcessPaymentResultResponse> HandleAsync(ProcessPaymentResultRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);

        if (order is null)
            throw new InvalidOperationException($"Order with ID {request.OrderId} was not found.");

        switch (request.Status)
        {
            case PaymentStatus.Succeeded:
                order.MarkAsPaid();
                break;

            case PaymentStatus.Failed:
                order.MarkAsFailed();
                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(request.Status), "Unsupported payment status.");
        }

        await _orderRepository.UpdateAsync(order, cancellationToken);

        return ProcessPaymentResultMapper.ToResponse(order);
    }
}
