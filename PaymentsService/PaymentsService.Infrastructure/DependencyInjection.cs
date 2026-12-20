using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PaymentsService.Infrastructure.Persistence;
using PaymentsService.Infrastructure.Repositories;
using PaymentsService.UseCases.Interfaces;
using PaymentsService.Infrastructure.Messaging.RabbitMq;
using PaymentsService.Infrastructure.BackgroundServices;

namespace PaymentsService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<PaymentsDbContext>(options => options.UseNpgsql(connectionString));

        services.AddSingleton<RabbitMqConnection>();
        services.AddHostedService<OrderCreatedConsumer>();
        services.AddScoped<OutboxPublisher>();
        services.AddHostedService<OutboxBackgroundService>();

        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IPaymentProcessingRepository, PaymentProcessingRepository>();

        return services;
    }
}
