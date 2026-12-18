namespace GMForce.Bricks.Tests.Initialization.Converters.Sources;

internal static class MissingDateSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData("null").SetArgDisplayNames("null"),
        new TestCaseData(Dates.Json(string.Empty)).SetArgDisplayNames("empty"),
        new TestCaseData(Dates.Json(" ")).SetArgDisplayNames("whitespace"),
    ];
}
