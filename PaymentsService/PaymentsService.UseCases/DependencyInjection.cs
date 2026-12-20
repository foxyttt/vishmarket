using Microsoft.Extensions.DependencyInjection;
using PaymentsService.UseCases.CreateAccount;
using PaymentsService.UseCases.Deposit;
using PaymentsService.UseCases.GetBalance;
using PaymentsService.UseCases.ProcessPayment;

namespace PaymentsService.UseCases;

public static class DependencyInjection
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<ICreateAccountRequestHandler, CreateAccountRequestHandler>();
        services.AddScoped<IDepositRequestHandler, DepositRequestHandler>();
        services.AddScoped<IGetBalanceRequestHandler, GetBalanceRequestHandler>();
        services.AddScoped<IProcessPaymentRequestHandler, ProcessPaymentRequestHandler>();

        return services;
    }
}
