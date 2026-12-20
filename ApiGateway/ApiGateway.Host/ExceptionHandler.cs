using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Refit;

namespace ApiGateway.Host;

internal sealed class ExceptionHandler : IExceptionHandler
{
    private readonly ILogger<ExceptionHandler> _logger;

    public ExceptionHandler(ILogger<ExceptionHandler> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);

        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problemDetails = exception switch
        {
            ApiException apiException => HandleApiException(apiException),

            HttpRequestException => new Microsoft.AspNetCore.Mvc.ProblemDetails
            {
                Status = StatusCodes.Status502BadGateway,
                Title = "Bad Gateway",
                Detail = "A downstream service is unavailable."
            },

            TaskCanceledException when !httpContext.RequestAborted.IsCancellationRequested =>
                new Microsoft.AspNetCore.Mvc.ProblemDetails
                {
                    Status = StatusCodes.Status504GatewayTimeout,
                    Title = "Gateway Timeout",
                    Detail = "A downstream service request timed out."
                },

            _ => new Microsoft.AspNetCore.Mvc.ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Internal Server Error",
                Detail = "An unexpected error occurred."
            }
        };

        if (problemDetails.Status >= 500)
            _logger.LogError(exception, "Request failed with status code {StatusCode}.", problemDetails.Status);
        else
            _logger.LogWarning(exception, "Request failed with status code {StatusCode}.", problemDetails.Status);

        httpContext.Response.StatusCode = problemDetails.Status.Value;

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }

    private static Microsoft.AspNetCore.Mvc.ProblemDetails HandleApiException(ApiException exception)
    {
        var downstreamStatusCode = (int)exception.StatusCode;

        if (downstreamStatusCode >= 400 && downstreamStatusCode < 500)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(exception.Content))
                {
                    var problemDetails = JsonSerializer.Deserialize<Microsoft.AspNetCore.Mvc.ProblemDetails>(
                        exception.Content,
                        new JsonSerializerOptions(JsonSerializerDefaults.Web));

                    if (problemDetails is not null)
                    {
                        problemDetails.Status = downstreamStatusCode;
                        return problemDetails;
                    }
                }
            }
            catch (JsonException)
            {
            }

            return new Microsoft.AspNetCore.Mvc.ProblemDetails
            {
                Status = downstreamStatusCode,
                Title = "Request Failed",
                Detail = "The downstream service rejected the request."
            };
        }

        return new Microsoft.AspNetCore.Mvc.ProblemDetails
        {
            Status = StatusCodes.Status502BadGateway,
            Title = "Bad Gateway",
            Detail = "A downstream service returned an error."
        };
    }
}
