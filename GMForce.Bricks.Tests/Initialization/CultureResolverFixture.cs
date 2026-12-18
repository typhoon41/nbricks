using System.Globalization;
using GMForce.Bricks.Initialization;
using GMForce.Bricks.Tests.Initialization.Sources;

namespace GMForce.Bricks.Tests.Initialization;

internal sealed class CultureResolverFixture
{
    [Test]
    public void RequireSupportedLanguage()
    {
        Action act = () => _ = new CultureResolver([]);

        act.ShouldThrow<ArgumentException>();
    }

    [TestCaseSource(typeof(RequestedCultureSource), nameof(RequestedCultureSource.Cases))]
    public void SetSupportedCultureOrDefault(RequestedCultureData row)
    {
        var resolver = new CultureResolver([Cultures.Default, Cultures.Secondary]);

        resolver.SetCulture(row.Requested);

        new[] { CultureInfo.CurrentCulture.Name, CultureInfo.CurrentUICulture.Name }.ShouldEqual([row.Expected, row.Expected]);
    }
}
