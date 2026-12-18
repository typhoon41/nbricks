using GMForce.Bricks.Initialization.Http;
using GMForce.Bricks.Tests.Initialization.Http.Sources;

namespace GMForce.Bricks.Tests.Initialization.Http;

internal sealed class CamelCaseResolverFixture
{
    [TestCaseSource(typeof(PropertyNameSource), nameof(PropertyNameSource.Cases))]
    public void CamelCasePropertyName(PropertyNameData row) =>
        CamelCaseResolver.ResolvePropertyName(typeof(BookingRequest), row.Member, row.Expression).ShouldEqual(row.Expected);
}
