using OrdersService.Models;

namespace OrdersService.UseCases.ProcessPaymentResult;

public static class ProcessPaymentResultMapper
{
    public static ProcessPaymentResultResponse ToResponse(Order order)
    {
        return new ProcessPaymentResultResponse(order.Id, order.Status);
    }
}
