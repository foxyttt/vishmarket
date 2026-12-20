
using PaymentsService.UseCases.CreateAccount;
using PaymentsService.UseCases.Deposit;
using PaymentsService.UseCases.GetBalance;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace PaymentsService.Presentation.Endpoints;

public static class PaymentsEndpoints
{
    public static WebApplication MapPaymentsEndpoints(this WebApplication app)
    {
        app.MapGroup("/api/payments")
            .WithTags("Payments")
            .MapCreateAccount()
            .MapDeposit()
            .MapGetBalance();

        return app;
    }

    private static RouteGroupBuilder MapCreateAccount(this RouteGroupBuilder group)
    {
        group.MapPost("/accounts", async (CreateAccountRequest request, ICreateAccountRequestHandler handler,
            CancellationToken cancellationToken) =>
        {
            var response = await handler.HandleAsync(request, cancellationToken);

            return Results.Ok(response);
        })
        .WithName("CreateAccount")
        .WithSummary("Create account")
        .WithDescription("Create a payment account for a user");

        return group;
    }

    private static RouteGroupBuilder MapDeposit(this RouteGroupBuilder group)
    {
        group.MapPost("/accounts/{userId:guid}/deposit", async (Guid userId, DepositRequest request,
            IDepositRequestHandler handler,
            CancellationToken cancellationToken) =>
        {
            var depositRequest = request with { UserId = userId };
            var response = await handler.HandleAsync(depositRequest, cancellationToken);

            return Results.Ok(response);
        })
        .WithName("Deposit")
        .WithSummary("Deposit funds")
        .WithDescription("Add funds to a user's payment account");

        return group;
    }

    private static RouteGroupBuilder MapGetBalance(this RouteGroupBuilder group)
    {
        group.MapGet("/accounts/{userId:guid}/balance", async (Guid userId, IGetBalanceRequestHandler handler,
            CancellationToken cancellationToken) =>
        {
            var request = new GetBalanceRequest(userId);
            var response = await handler.HandleAsync(request, cancellationToken);

            return Results.Ok(response);
        })
        .WithName("GetBalance")
        .WithSummary("Get account balance")
        .WithDescription("Get the current balance of a user's payment account");

        return group;
    }
}
