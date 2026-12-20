using Microsoft.EntityFrameworkCore;
using PaymentsService.Infrastructure;
using PaymentsService.Infrastructure.Messaging.RabbitMq;
using PaymentsService.Infrastructure.Persistence;
using PaymentsService.Presentation.Endpoints;
using PaymentsService.UseCases;

namespace PaymentsService.Host;

internal class Program
{
    static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services
            .AddUseCases()
            .AddInfrastructure(builder.Configuration.GetConnectionString("PaymentsDb")
                ?? throw new InvalidOperationException("PaymentsDb connection string is not configured."));

        builder.Services.Configure<RabbitMqOptions>(builder.Configuration.GetSection(RabbitMqOptions.SectionName));

        builder.Services
            .AddExceptionHandler<ExceptionHandler>()
            .AddProblemDetails();

        builder.Services.AddOpenApi();

        var app = builder.Build();

        app.UseExceptionHandler();

        await using (var scope = app.Services.CreateAsyncScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<PaymentsDbContext>();

            await dbContext.Database.MigrateAsync();
        }

        app.MapOpenApi();

        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/openapi/v1.json", "Payments Service");
        });

        app.MapPaymentsEndpoints();

        await app.RunAsync();
    }
}
