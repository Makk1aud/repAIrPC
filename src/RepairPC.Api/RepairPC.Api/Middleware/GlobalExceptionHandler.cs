using Microsoft.AspNetCore.Diagnostics;
using RepairPC.Shared.Exceptions;
using Serilog;

namespace RepairPC.Api.Middleware;

internal sealed class GlobalExceptionHandler(IDiagnosticContext diagnostics) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, detail) = exception switch
        {
            RequestValidationException => (StatusCodes.Status400BadRequest, exception.Message),
            NotFoundException => (StatusCodes.Status404NotFound, exception.Message),
            ConflictException => (StatusCodes.Status409Conflict, exception.Message),
            BadHttpRequestException badRequest => (badRequest.StatusCode, "The HTTP request is invalid."),
            DependencyUnavailableException => (StatusCodes.Status503ServiceUnavailable,
                "A required service is temporarily unavailable."),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };

        // Enrich the single request log without including credentials or signed URLs in exception messages.
        diagnostics.Set("ExceptionType", exception.GetType().Name);
        diagnostics.Set("ErrorDetail", detail);
        if (statusCode >= 500)
        {
            var cause = exception.GetBaseException();
            diagnostics.Set("CauseType", cause.GetType().FullName);
            diagnostics.Set("StackTrace", cause.StackTrace);
        }

        await Results.Problem(statusCode: statusCode, detail: detail).ExecuteAsync(httpContext);
        return true;
    }
}
