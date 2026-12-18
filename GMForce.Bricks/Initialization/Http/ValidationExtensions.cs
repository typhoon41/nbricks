using System.Diagnostics.CodeAnalysis;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace GMForce.Bricks.Initialization.Http;

[ExcludeFromCodeCoverage]
internal static class ValidationExtensions
{
    internal static void UseCamelCasePropertyNames() => ValidatorOptions.Global.PropertyNameResolver = CamelCaseResolver.ResolvePropertyName;

    extension(ApiBehaviorOptions options)
    {
        internal void FluentValidationBehavior() => options.InvalidModelStateResponseFactory = context =>
            new BadRequestObjectResult(new ValidationProblemDetails(context.ModelState))
            {
                ContentTypes = { "application/problem+json", "application/problem+xml" }
            };
    }
}
