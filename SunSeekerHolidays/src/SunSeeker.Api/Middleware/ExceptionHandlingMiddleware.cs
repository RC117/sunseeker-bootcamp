using System.Net;
using SunSeeker.Domain.Exceptions;

namespace SunSeeker.Api.Middleware;

// ============================================================================
// BEST PRACTICE: Global exception handling middleware.
//
// Instead of wrapping every endpoint in try/catch, we handle exceptions
// centrally. Each exception type maps to an HTTP status code:
//
//   NotFoundException         → 404 Not Found
//   ArgumentException         → 400 Bad Request
//   BookingException           → 422 Unprocessable Entity (business rule violation)
//   Everything else            → 500 Internal Server Error
//
// Tester's Insight: This gives you predictable, consistent error responses
// across the entire API. Every error returns the same JSON shape:
// { "error": "message", "type": "ExceptionType" }
// ============================================================================

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, errorType) = exception switch
        {
            NotFoundException => (HttpStatusCode.NotFound, "NotFound"),
            CancellationDeadlineException => (HttpStatusCode.UnprocessableEntity, "CancellationDeadline"),
            DestinationFullException => (HttpStatusCode.UnprocessableEntity, "DestinationFull"),
            BookingException => (HttpStatusCode.UnprocessableEntity, "BookingError"),
            ArgumentNullException => (HttpStatusCode.BadRequest, "MissingArgument"),
            ArgumentOutOfRangeException => (HttpStatusCode.BadRequest, "OutOfRange"),
            ArgumentException => (HttpStatusCode.BadRequest, "InvalidArgument"),
            _ => (HttpStatusCode.InternalServerError, "InternalError")
        };

        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        // BEST PRACTICE: Don't leak internal details in production.
        // In development, the full message is helpful. In production, be more guarded.
        var response = new
        {
            error = exception.Message,
            type = errorType,
            status = (int)statusCode
        };

        await context.Response.WriteAsJsonAsync(response);
    }
}
