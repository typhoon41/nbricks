namespace GMForce.Bricks.Tests.Requests.Sources;

internal static class PageCountSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new PageCountData(PageSizes.Zero, 50, 0)).SetArgDisplayNames("noPageSize"),
        new TestCaseData(new PageCountData(PageSizes.Ten, 0, 0)).SetArgDisplayNames("noItems"),
        new TestCaseData(new PageCountData(PageSizes.Ten, 100, 10)).SetArgDisplayNames("fullPages"),
        new TestCaseData(new PageCountData(PageSizes.Ten, 101, 11)).SetArgDisplayNames("partialLastPage"),
    ];
}
