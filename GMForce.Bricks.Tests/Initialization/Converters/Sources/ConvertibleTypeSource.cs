namespace GMForce.Bricks.Tests.Initialization.Converters.Sources;

internal static class ConvertibleTypeSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new ConvertibleTypeData(typeof(DateOnly), true)).SetArgDisplayNames("date"),
        new TestCaseData(new ConvertibleTypeData(typeof(DateOnly?), true)).SetArgDisplayNames("optionalDate"),
        new TestCaseData(new ConvertibleTypeData(typeof(DateTime), false)).SetArgDisplayNames("dateTime"),
    ];
}
