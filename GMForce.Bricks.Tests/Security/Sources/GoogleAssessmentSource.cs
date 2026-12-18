using GMForce.Bricks.Tests.Security.Outcomes;

namespace GMForce.Bricks.Tests.Security.Sources;

internal static class GoogleAssessmentSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new GoogleAssessmentData(false, Scores.BelowThreshold, CaptchaOutcome.Rejected(clientsCreated: 1)))
            .SetArgDisplayNames("invalidLowScore"),
        new TestCaseData(new GoogleAssessmentData(true, Scores.AboveThreshold, CaptchaOutcome.Passed(clientsCreated: 1)))
            .SetArgDisplayNames("validHighScore"),
    ];
}
