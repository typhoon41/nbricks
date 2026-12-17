using System.Diagnostics.CodeAnalysis;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace GMForce.Bricks.Initialization.Http;

[ExcludeFromCodeCoverage]
internal static class ValidationExtensions
{
    internal static void UseCamelCasePropertyNames() => ValidatorOptions.Global.PropertyNameResolver = CamelCaseResolver.ResolvePropertyName;

    internal static void FluentValidationBehavior(this ApiBehaviorOptions options) => options.InvalidModelStateResponseFactory = context => context.HttpContext.InvalidResponseFrom(context.ModelState);
}
