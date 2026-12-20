using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OrdersService.Infrastructure.BackgroundServices;
using OrdersService.Infrastructure.Messaging.RabbitMq;
using OrdersService.Infrastructure.Persistence;
using OrdersService.Infrastructure.Repositories;
using OrdersService.UseCases.Interfaces;

namespace OrdersService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<OrdersDbContext>(options => options.UseNpgsql(connectionString));

        services.AddScoped<IOrderRepository, OrderRepository>();

        services.AddSingleton<RabbitMqConnection>();

        services.AddHostedService<PaymentProcessedConsumer>();

        services.AddScoped<OutboxPublisher>();
        services.AddHostedService<OutboxBackgroundService>();

        return services;
    }
}
