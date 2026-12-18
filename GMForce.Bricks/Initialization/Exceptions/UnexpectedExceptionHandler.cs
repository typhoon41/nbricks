using GMForce.Bricks.Configuration;
using GMForce.Bricks.Initialization.Http;
using GMForce.Bricks.Logging.Contracts;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace GMForce.Bricks.Initialization.Exceptions;

/// <summary>
/// Answers any other exception with a 500 that carries the message in Development only, and emails the developer
/// outside Development.
/// </summary>
internal sealed class UnexpectedExceptionHandler(IProblemDetailsService problemDetailsService, IHostEnvironment environment,
    ILogger<UnexpectedExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Unexpected error");
        if (!environment.IsDevelopment())
        {
            await NotifyDeveloperAbout(httpContext, exception);
        }

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        _ = await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Title = "An unexpected error occurred!",
                Instance = httpContext.Request.Path,
                Status = StatusCodes.Status500InternalServerError,
                Detail = environment.IsDevelopment() ? exception.Message : string.Empty
            }
        });
        return true;
    }

    private async Task NotifyDeveloperAbout(HttpContext httpContext, Exception exception)
    {
        try
        {
            var emailService = httpContext.Resolve<ISendEmail>();
            var developer = httpContext.Resolve<DeveloperContact>();
            await emailService.Send(developer.Email, "Unhandled exception occurred!", $"{exception.Message}: {exception.StackTrace}");
        }
#pragma warning disable CA1031 // A failed notification must never replace the 500 response of the original error.
        catch (Exception notificationException)
#pragma warning restore CA1031
        {
            logger.LogError(notificationException, "Notifying the developer about '{OriginalError}' failed", exception.Message);
        }
    }
}
