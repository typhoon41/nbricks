using FluentValidation;
using GMForce.Bricks.Initialization.Http;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace GMForce.Bricks.Initialization.Exceptions;

/// <summary>Answers a <see cref="ValidationException"/> thrown past the validation filter with a 400.</summary>
internal sealed class ValidationExceptionHandler(IProblemDetailsService problemDetailsService,
    ILogger<ValidationExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not ValidationException validationException)
        {
            return false;
        }

        logger.LogDebug(exception, "Validation exception");
        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
        _ = await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = httpContext.InvalidResponseFrom(validationException)
        });
        return true;
    }
}
