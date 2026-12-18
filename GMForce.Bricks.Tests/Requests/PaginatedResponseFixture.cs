using GMForce.Bricks.Requests;
using GMForce.Bricks.Tests.Requests.Sources;

namespace GMForce.Bricks.Tests.Requests;

internal sealed class PaginatedResponseFixture
{
    [TestCaseSource(typeof(PageCountSource), nameof(PageCountSource.Cases))]
    public void CountPagesCoveringEveryItem(PageCountData row)
    {
        var response = new PaginatedResponse<string>(row.PageSize) { TotalCount = row.TotalCount };

        response.TotalPages.ShouldEqual(row.Expected);
    }
}
