namespace GMForce.Bricks.Tests.Security.Sources;

internal static class MissingHeadersSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(CaptchaHeaders.None).SetArgDisplayNames("none"),
        new TestCaseData(CaptchaHeaders.TokenOnly).SetArgDisplayNames("tokenOnly"),
        new TestCaseData(CaptchaHeaders.ActionOnly).SetArgDisplayNames("actionOnly"),
    ];
}
