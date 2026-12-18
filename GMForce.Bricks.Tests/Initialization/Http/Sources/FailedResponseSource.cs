using System.Net;

namespace GMForce.Bricks.Tests.Initialization.Http.Sources;

internal static class FailedResponseSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new FailedResponseData(HttpStatusCode.InternalServerError, "{}", nameof(HttpRequestException)))
            .SetArgDisplayNames("serverError"),
        new TestCaseData(new FailedResponseData(HttpStatusCode.OK, "null", nameof(InvalidOperationException))).SetArgDisplayNames("nullBody"),
    ];
}
