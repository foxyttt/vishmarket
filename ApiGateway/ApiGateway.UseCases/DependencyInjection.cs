using ApiGateway.UseCases.CreateAccount;
using ApiGateway.UseCases.CreateOrder;
using ApiGateway.UseCases.Deposit;
using ApiGateway.UseCases.GetBalance;
using ApiGateway.UseCases.GetOrderStatus;
using ApiGateway.UseCases.GetOrders;
using Microsoft.Extensions.DependencyInjection;

namespace ApiGateway.UseCases;

public static class DependencyInjection
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<ICreateOrderRequestHandler, CreateOrderRequestHandler>();
        services.AddScoped<IGetOrdersRequestHandler, GetOrdersRequestHandler>();
        services.AddScoped<IGetOrderStatusRequestHandler, GetOrderStatusRequestHandler>();

        services.AddScoped<ICreateAccountRequestHandler, CreateAccountRequestHandler>();
        services.AddScoped<IDepositRequestHandler, DepositRequestHandler>();
        services.AddScoped<IGetBalanceRequestHandler, GetBalanceRequestHandler>();

        return services;
    }
}
