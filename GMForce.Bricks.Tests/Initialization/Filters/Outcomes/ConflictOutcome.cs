using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GMForce.Bricks.Tests.Initialization.Filters.Outcomes;

internal sealed record ConflictOutcome(bool Handled, string Result)
{
    internal static ConflictOutcome Conflict => new(true, nameof(ConflictResult));
    internal static ConflictOutcome Untouched => new(false, string.Empty);

    internal static ConflictOutcome Of(ExceptionContext context) =>
        new(context.ExceptionHandled, context.Result?.GetType().Name ?? string.Empty);
}
