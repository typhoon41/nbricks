using System.Diagnostics.CodeAnalysis;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using ValidationException = FluentValidation.ValidationException;

namespace GMForce.Bricks.Initialization.Http;

[ExcludeFromCodeCoverage]
internal static class ContextExtensions
{
    extension(HttpContext httpContext)
    {
        internal T Resolve<T>() =>
            httpContext.RequestServices.GetService<T>() ?? throw new InvalidOperationException("Trying to get non-existent service!");

        internal ValidationProblemDetails InvalidResponseFrom(ValidationException validationException)
        {
            ArgumentNullException.ThrowIfNull(validationException);

            var problemDetails = new ValidationProblemDetails
            {
                Instance = httpContext.Request.Path,
                Status = StatusCodes.Status400BadRequest,
                Type = "https://asp.net/core",
                Detail = "Please refer to the errors property for additional details."
            };
            CopyErrorsFrom(problemDetails, validationException.Errors);
            return problemDetails;
        }
    }

    private static void CopyErrorsFrom(ValidationProblemDetails problemDetails, IEnumerable<ValidationFailure> validationErrors)
    {
        foreach (var validationError in validationErrors)
        {
            var key = validationError.PropertyName;
            if (!problemDetails.Errors.TryGetValue(key, out var messages))
            {
                messages = [];
            }

            problemDetails.Errors[key] = [.. messages, validationError.ErrorMessage];
        }
    }
}
