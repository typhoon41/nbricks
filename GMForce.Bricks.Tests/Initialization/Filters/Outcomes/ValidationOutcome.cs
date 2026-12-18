using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GMForce.Bricks.Tests.Initialization.Filters.Outcomes;

/// <summary>Whether the action ran, and otherwise the status, content types and errors of the 400 answered instead.</summary>
internal sealed record ValidationOutcome(bool Continued, int Status, string[] ContentTypes, string[] Errors)
{
    internal static ValidationOutcome Passed => new(true, 0, [], []);

    internal static ValidationOutcome Rejected(params string[] errors) =>
        new(false, 400, ["application/problem+json", "application/problem+xml"], errors);

    internal static ValidationOutcome Of(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var continued = Fake.GetCalls(next).Any();
        return context.Result is BadRequestObjectResult { Value: ValidationProblemDetails details } result
            ? new(continued, result.StatusCode ?? 0, [.. result.ContentTypes],
                [.. details.Errors.SelectMany(error => error.Value.Select(message => $"{error.Key}: {message}"))])
            : new(continued, 0, [], []);
    }
}
