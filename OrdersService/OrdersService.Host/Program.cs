using Microsoft.EntityFrameworkCore;
using OrdersService.Infrastructure;
using OrdersService.Infrastructure.Messaging.RabbitMq;
using OrdersService.Infrastructure.Persistence;
using OrdersService.Presentation.Endpoints;
using OrdersService.UseCases;
using System.Text.Json.Serialization;

namespace OrdersService.Host;

internal class Program
{
    static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services
            .AddUseCases()
            .AddInfrastructure(builder.Configuration.GetConnectionString("OrdersDb")
                ?? throw new InvalidOperationException("OrdersDb connection string is not configured."));

        builder.Services.Configure<RabbitMqOptions>(builder.Configuration.GetSection(RabbitMqOptions.SectionName));

        builder.Services.ConfigureHttpJsonOptions(options =>
                options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        builder.Services
            .AddExceptionHandler<ExceptionHandler>()
            .AddProblemDetails();

        builder.Services.AddOpenApi();

        var app = builder.Build();

        app.UseExceptionHandler();

        await using (var scope = app.Services.CreateAsyncScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();

            await dbContext.Database.MigrateAsync();
        }

        app.MapOpenApi();

        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/openapi/v1.json", "Orders Service");
        });

        app.MapOrdersEndpoints();

        await app.RunAsync();
    }
}
