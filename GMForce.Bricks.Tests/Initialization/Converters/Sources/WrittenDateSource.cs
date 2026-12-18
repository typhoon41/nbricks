namespace GMForce.Bricks.Tests.Initialization.Converters.Sources;

internal static class WrittenDateSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new WrittenDateData(Dates.Expected, Dates.Json(Dates.AmericanShortDate))).SetArgDisplayNames("date"),
        new TestCaseData(new WrittenDateData(new OptionalDate(Dates.Expected), $"{{\"Value\":{Dates.Json(Dates.AmericanShortDate)}}}"))
            .SetArgDisplayNames("optionalDate"),
        new TestCaseData(new WrittenDateData(new OptionalDate(null), "{\"Value\":null}")).SetArgDisplayNames("missingDate"),
    ];
}
