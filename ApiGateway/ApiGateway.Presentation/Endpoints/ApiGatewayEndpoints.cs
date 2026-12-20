using ApiGateway.UseCases.CreateAccount;
using ApiGateway.UseCases.CreateOrder;
using ApiGateway.UseCases.Deposit;
using ApiGateway.UseCases.GetBalance;
using ApiGateway.UseCases.GetOrderStatus;
using ApiGateway.UseCases.GetOrders;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace ApiGateway.Presentation.Endpoints;

public static class ApiGatewayEndpoints
{
    public static WebApplication MapApiGatewayEndpoints(this WebApplication app)
    {
        app.MapGroup("/api")
            .WithTags("API Gateway")
            .MapOrdersEndpoints()
            .MapPaymentsEndpoints();

        return app;
    }

    private static RouteGroupBuilder MapOrdersEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/orders", CreateOrder);
        group.MapGet("/orders/{userId:guid}", GetOrders);
        group.MapGet("/orders/{orderId:guid}/status", GetOrderStatus);

        return group;
    }

    private static RouteGroupBuilder MapPaymentsEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/payments/accounts", CreateAccount);
        group.MapPost("/payments/accounts/{userId:guid}/deposit", Deposit);
        group.MapGet("/payments/accounts/{userId:guid}/balance", GetBalance);

        return group;
    }

    private static async Task<IResult> CreateOrder(CreateOrderRequest request, ICreateOrderRequestHandler handler,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(request, cancellationToken);

        return Results.Ok(response);
    }

    private static async Task<IResult> GetOrders(Guid userId, IGetOrdersRequestHandler handler, CancellationToken cancellationToken)
    {
        var request = new GetOrdersRequest(userId);

        var response = await handler.HandleAsync(request, cancellationToken);

        return Results.Ok(response);
    }

    private static async Task<IResult> GetOrderStatus(Guid orderId, IGetOrderStatusRequestHandler handler,
        CancellationToken cancellationToken)
    {
        var request = new GetOrderStatusRequest(orderId);

        var response = await handler.HandleAsync(request, cancellationToken);

        return Results.Ok(response);
    }

    private static async Task<IResult> CreateAccount(CreateAccountRequest request, ICreateAccountRequestHandler handler,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(request, cancellationToken);

        return Results.Ok(response);
    }

    private static async Task<IResult> Deposit(Guid userId, DepositRequest request, IDepositRequestHandler handler,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(request with { UserId = userId }, cancellationToken);

        return Results.Ok(response);
    }

    private static async Task<IResult> GetBalance(Guid userId, IGetBalanceRequestHandler handler, CancellationToken cancellationToken)
    {
        var request = new GetBalanceRequest(userId);

        var response = await handler.HandleAsync(request, cancellationToken);

        return Results.Ok(response);
    }
}
