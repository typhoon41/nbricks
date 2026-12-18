namespace GMForce.Bricks.Tests.Initialization.Filters.Sources;

internal static class ModelStateSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new ModelStateData(true, 0)).SetArgDisplayNames("validModel"),
        new TestCaseData(new ModelStateData(false, 1)).SetArgDisplayNames("invalidModel"),
    ];
}
