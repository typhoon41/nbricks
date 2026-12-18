using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace GMForce.Bricks.Initialization.Filters;

/// <summary>
/// Validates every action argument that has an <see cref="IValidator{T}"/> registered, asynchronously, so rules such
/// as <c>MustAsync</c> run. Failures answer with the API's invalid model state response, keyed by property name.
/// </summary>
public sealed class FluentValidationFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);

        foreach (var argument in context.ActionArguments.Values.OfType<object>())
        {
            await Validate(argument, context);
        }

        if (!context.ModelState.IsValid)
        {
            var behavior = context.HttpContext.RequestServices.GetRequiredService<IOptions<ApiBehaviorOptions>>().Value;
            context.Result = behavior.InvalidModelStateResponseFactory(context);
            return;
        }

        _ = await next();
    }

    private static async Task Validate(object argument, ActionExecutingContext context)
    {
        var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
        if (context.HttpContext.RequestServices.GetService(validatorType) is not IValidator validator)
        {
            return;
        }

        var result = await validator.ValidateAsync(new ValidationContext<object>(argument), context.HttpContext.RequestAborted);
        foreach (var failure in result.Errors)
        {
            context.ModelState.AddModelError(failure.PropertyName, failure.ErrorMessage);
        }
    }
}
