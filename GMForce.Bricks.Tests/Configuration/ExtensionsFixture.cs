using GMForce.Bricks.Configuration;
using Microsoft.Extensions.Configuration;

namespace GMForce.Bricks.Tests.Configuration;

internal sealed class ExtensionsFixture
{
    private const string Section = "Greeting";

    [Test]
    public void ResolvePresentSection()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection([new($"{Section}:{nameof(Greeting.Value)}", Greeting.Hello.Value)])
            .Build();

        var greeting = configuration.ResolveFrom<Greeting>(Section);

        greeting.ShouldEqual(Greeting.Hello);
    }

    [Test]
    public void RejectMissingSection()
    {
        var configuration = new ConfigurationBuilder().Build();

        Action act = () => configuration.ResolveFrom<Greeting>(Section);

        act.ShouldThrow<InvalidOperationException>();
    }
}
