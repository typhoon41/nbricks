namespace GMForce.Bricks.Tests.Initialization.Converters.Sources;

internal static class InvalidDateSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData("null").SetArgDisplayNames("null"),
        new TestCaseData(Dates.Json(string.Empty)).SetArgDisplayNames("empty"),
        new TestCaseData(Dates.Json(Dates.UnsupportedFormat)).SetArgDisplayNames("unsupportedFormat"),
    ];
}
