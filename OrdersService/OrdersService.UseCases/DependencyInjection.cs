using Microsoft.Extensions.DependencyInjection;
using OrdersService.UseCases.CreateOrder;
using OrdersService.UseCases.GetOrders;
using OrdersService.UseCases.GetOrderStatus;
using OrdersService.UseCases.ProcessPaymentResult;

namespace OrdersService.UseCases;

public static class DependencyInjection
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<ICreateOrderRequestHandler, CreateOrderRequestHandler>();
        services.AddScoped<IGetOrdersRequestHandler, GetOrdersRequestHandler>();
        services.AddScoped<IProcessPaymentResultRequestHandler, ProcessPaymentResultRequestHandler>();
        services.AddScoped<IGetOrderStatusRequestHandler, GetOrderStatusRequestHandler>();

        return services;
    }
}
