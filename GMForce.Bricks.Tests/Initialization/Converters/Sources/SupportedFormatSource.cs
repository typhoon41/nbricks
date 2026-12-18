namespace GMForce.Bricks.Tests.Initialization.Converters.Sources;

internal static class SupportedFormatSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(Dates.ShortDotFormat).SetArgDisplayNames("shortDot"),
        new TestCaseData(Dates.SlashFormat).SetArgDisplayNames("slash"),
        new TestCaseData(Dates.DotFormat).SetArgDisplayNames("dot"),
    ];
}
