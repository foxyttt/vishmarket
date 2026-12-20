using ApiGateway.Infrastructure.Clients;
using ApiGateway.UseCases.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Refit;

namespace ApiGateway.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var ordersUrl = configuration["Services:OrdersUrl"]
            ?? throw new InvalidOperationException("OrdersUrl is not configured.");

        var paymentsUrl = configuration["Services:PaymentsUrl"]
            ?? throw new InvalidOperationException("PaymentsUrl is not configured.");

        services.AddRefitClient<IOrdersApi>().ConfigureHttpClient(client =>
            {
                client.BaseAddress = new Uri(ordersUrl);
            }
        );

        services.AddRefitClient<IPaymentsApi>().ConfigureHttpClient(client =>
            {
                client.BaseAddress = new Uri(paymentsUrl);
            }
        );

        services.AddScoped<IOrdersClient, OrdersClient>();
        services.AddScoped<IPaymentsClient, PaymentsClient>();

        return services;
    }
}
