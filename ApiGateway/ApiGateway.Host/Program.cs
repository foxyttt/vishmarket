using ApiGateway.Infrastructure;
using ApiGateway.Presentation.Endpoints;
using ApiGateway.UseCases;

namespace ApiGateway.Host;

internal class Program
{
    static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services
            .AddUseCases()
            .AddInfrastructure(builder.Configuration);

        builder.Services
            .AddExceptionHandler<ExceptionHandler>()
            .AddProblemDetails();

        builder.Services.AddOpenApi();

        var app = builder.Build();

        app.UseExceptionHandler();

        app.MapOpenApi();

        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/openapi/v1.json", "API Gateway");
        });

        app.MapApiGatewayEndpoints();

        app.Run();
    }
}
