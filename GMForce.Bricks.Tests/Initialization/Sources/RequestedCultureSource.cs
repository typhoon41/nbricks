namespace GMForce.Bricks.Tests.Initialization.Sources;

internal static class RequestedCultureSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new RequestedCultureData(Cultures.Secondary, Cultures.Secondary)).SetArgDisplayNames("supported"),
        new TestCaseData(new RequestedCultureData(Cultures.Unknown, Cultures.Default)).SetArgDisplayNames("unsupported"),
        new TestCaseData(new RequestedCultureData(string.Empty, Cultures.Default)).SetArgDisplayNames("missing"),
    ];
}
