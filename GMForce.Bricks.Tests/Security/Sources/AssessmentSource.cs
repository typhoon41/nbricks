namespace GMForce.Bricks.Tests.Security.Sources;

internal static class AssessmentSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new AssessmentData(false, Scores.BelowThreshold, true)).SetArgDisplayNames("invalidTokenLowScore"),
        new TestCaseData(new AssessmentData(true, Scores.BelowThreshold, false)).SetArgDisplayNames("validTokenLowScore"),
        new TestCaseData(new AssessmentData(false, Scores.AboveThreshold, false)).SetArgDisplayNames("invalidTokenHighScore"),
    ];
}
