namespace GMForce.Bricks.Tests.Initialization.Filters.Sources;

internal static class ModelStateSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new ModelStateData(true, false)).SetArgDisplayNames("validModel"),
        new TestCaseData(new ModelStateData(false, true)).SetArgDisplayNames("invalidModel"),
    ];
}
