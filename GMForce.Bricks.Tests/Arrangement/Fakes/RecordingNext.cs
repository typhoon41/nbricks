using Microsoft.AspNetCore.Mvc.Filters;

namespace GMForce.Bricks.Tests.Arrangement.Fakes;

/// <summary>The rest of the action pipeline, recording whether a filter let the request through.</summary>
internal sealed class RecordingNext
{
    internal bool Invoked { get; private set; }

    internal Task<ActionExecutedContext> Next()
    {
        Invoked = true;
        return Task.FromResult(new ActionExecutedContextBuilder().Build());
    }
}
