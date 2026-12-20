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
            .MapOrdersEndpoints()
            .MapPaymentsEndpoints();

        return app;
    }

    private static RouteGroupBuilder MapOrdersEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/orders", CreateOrder)
            .WithName("CreateOrder")
            .WithTags("Orders")
            .WithSummary("Create order")
            .WithDescription("Create a new order and initiate its payment");

        group.MapGet("/orders/{userId:guid}", GetOrders)
            .WithName("GetOrders")
            .WithTags("Orders")
            .WithSummary("Get user orders")
            .WithDescription("Get all orders belonging to a user");

        group.MapGet("/orders/{orderId:guid}/status", GetOrderStatus)
            .WithName("GetOrderStatus")
            .WithTags("Orders")
            .WithSummary("Get order status")
            .WithDescription("Get the current status of an order");

        return group;
    }

    private static RouteGroupBuilder MapPaymentsEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/payments/accounts", CreateAccount)
            .WithName("CreateAccount")
            .WithTags("Payments")
            .WithSummary("Create account")
            .WithDescription("Create a payment account for a user");

        group.MapPost("/payments/accounts/{userId:guid}/deposit", Deposit)
            .WithName("Deposit")
            .WithTags("Payments")
            .WithSummary("Deposit funds")
            .WithDescription("Add funds to a user's payment account");

        group.MapGet("/payments/accounts/{userId:guid}/balance", GetBalance)
            .WithName("GetBalance")
            .WithTags("Payments")
            .WithSummary("Get account balance")
            .WithDescription("Get the current balance of a user's payment account");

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
