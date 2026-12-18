using Microsoft.AspNetCore.Http;

namespace GMForce.Bricks.Tests.Initialization.Filters.Sources;

internal static class ActionResultSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new ActionResultData(true, new ActionExecutedContextBuilder(), 1)).SetArgDisplayNames("success"),
        new TestCaseData(new ActionResultData(true, new ActionExecutedContextBuilder().WithStatusCode(StatusCodes.Status204NoContent), 1))
            .SetArgDisplayNames("noContent"),
        new TestCaseData(new ActionResultData(true, new ActionExecutedContextBuilder().WithException(new InvalidOperationException()), 0))
            .SetArgDisplayNames("exception"),
        new TestCaseData(new ActionResultData(true, new ActionExecutedContextBuilder().WithStatusCode(StatusCodes.Status404NotFound), 0))
            .SetArgDisplayNames("notFound"),
        new TestCaseData(new ActionResultData(true, new ActionExecutedContextBuilder().WithStatusCode(StatusCodes.Status302Found), 0))
            .SetArgDisplayNames("redirect"),
        new TestCaseData(new ActionResultData(false, new ActionExecutedContextBuilder(), 0)).SetArgDisplayNames("invalidModel"),
    ];
}
