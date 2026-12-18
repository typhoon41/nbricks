using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GMForce.Bricks.Tests.Security.Outcomes;

/// <summary>Whether the request went on, the result the filter answered with instead, and how many clients called Google.</summary>
internal sealed record CaptchaOutcome(bool Continued, string Result, int ClientsCreated)
{
    internal static CaptchaOutcome Passed(int clientsCreated) => new(true, string.Empty, clientsCreated);

    internal static CaptchaOutcome Rejected(int clientsCreated) => new(false, nameof(BadRequestResult), clientsCreated);

    internal static CaptchaOutcome Of(ActionExecutingContext context, RecordingNext next, SingleClientFactory factory) =>
        new(next.Invoked, context.Result?.GetType().Name ?? string.Empty, factory.Created);
}
