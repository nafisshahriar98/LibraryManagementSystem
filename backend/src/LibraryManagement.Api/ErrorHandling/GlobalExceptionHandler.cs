using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Application.Common.Exceptions;

namespace LibraryManagement.Api.ErrorHandling;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(
            exception,
            "An error occurred while processing {Method} {Path}",
            httpContext.Request.Method,
            httpContext.Request.Path);

        int statusCode;
        string title;
        string detail;

        switch (exception)
        {
            case UnauthorizedException:
                statusCode = StatusCodes.Status401Unauthorized;
                title = "Authentication failed";
                detail = exception.Message;
                break;

            case ArgumentException:
                statusCode = StatusCodes.Status400BadRequest;
                title = "Invalid request";
                detail = exception.Message;
                break;

            case InvalidOperationException:
                statusCode = StatusCodes.Status409Conflict;
                title = "Business rule violation";
                detail = exception.Message;
                break;

            case DbUpdateException:
                statusCode = StatusCodes.Status409Conflict;
                title = "Database conflict";
                detail =
                    "The requested database operation could not be completed.";
                break;

            default:
                statusCode =
                    StatusCodes.Status500InternalServerError;
                title = "Server error";
                detail =
                    "An unexpected error occurred. Please try again.";
                break;
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        problemDetails.Extensions["traceId"] =
            httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            cancellationToken);

        return true;
    }
}
