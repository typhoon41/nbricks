using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace GMForce.Bricks.Initialization.Exceptions;

[ExcludeFromCodeCoverage]
internal static class ExceptionHandlingExtensions
{
    extension(IServiceCollection services)
    {
        internal void AddExceptionHandlers()
        {
            _ = services.AddProblemDetails();
            _ = services.AddExceptionHandler<ValidationExceptionHandler>();
            _ = services.AddExceptionHandler<UnexpectedExceptionHandler>();
        }
    }

    extension(IApplicationBuilder application)
    {
        internal void UseExceptionHandlers() =>
            _ = application.UseExceptionHandler(new ExceptionHandlerOptions { AllowStatusCode404Response = true });
    }
}
