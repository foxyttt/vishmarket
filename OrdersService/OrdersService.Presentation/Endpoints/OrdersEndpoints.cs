
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using OrdersService.UseCases.CreateOrder;
using OrdersService.UseCases.GetOrders;
using OrdersService.UseCases.GetOrderStatus;

namespace OrdersService.Presentation.Endpoints;

public static class OrdersEndpoints
{
    public static WebApplication MapOrdersEndpoints(this WebApplication app)
    {
        app.MapGroup("/api/orders")
            .WithTags("Orders")
            .MapCreateOrder()
            .MapGetOrders()
            .MapGetOrderStatus();

        return app;
    }

    private static RouteGroupBuilder MapCreateOrder(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (CreateOrderRequest request, ICreateOrderRequestHandler handler, CancellationToken cancellationToken) =>
        {
            var response = await handler.HandleAsync(request, cancellationToken);

            return Results.Ok(response);
        })
        .WithName("CreateOrder")
        .WithSummary("Create order")
        .WithDescription("Create a new order and initiate its payment");

        return group;
    }

    private static RouteGroupBuilder MapGetOrders(this RouteGroupBuilder group)
    {
        group.MapGet("/{userId:guid}", async (Guid userId, IGetOrdersRequestHandler handler, CancellationToken cancellationToken) =>
        {
            var request = new GetOrdersRequest(userId);
            var response = await handler.HandleAsync(request, cancellationToken);

            return Results.Ok(response);
        })
        .WithName("GetOrders")
        .WithSummary("Get user orders")
        .WithDescription("Get all orders belonging to a user");

        return group;
    }

    private static RouteGroupBuilder MapGetOrderStatus(this RouteGroupBuilder group)
    {
        group.MapGet("/{orderId:guid}/status", async (Guid orderId, IGetOrderStatusRequestHandler handler, 
            CancellationToken cancellationToken) =>
        {
            var request = new GetOrderStatusRequest(orderId);
            var response = await handler.HandleAsync(request, cancellationToken);

            return Results.Ok(response);
        })
        .WithName("GetOrderStatus")
        .WithSummary("Get order status")
        .WithDescription("Get the current status of an order");

        return group;
    }
}
