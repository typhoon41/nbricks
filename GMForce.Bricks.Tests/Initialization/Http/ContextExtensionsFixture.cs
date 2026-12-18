using GMForce.Bricks.Initialization.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace GMForce.Bricks.Tests.Initialization.Http;

internal sealed class ContextExtensionsFixture
{
    [Test]
    public void ResolveRegisteredService()
    {
        var context = new DefaultHttpContext { RequestServices = new ServiceCollection().AddSingleton(Greeting.Hello).BuildServiceProvider() };

        var greeting = context.Resolve<Greeting>();

        greeting.ShouldEqual(Greeting.Hello);
    }

    [Test]
    public void RejectMissingService()
    {
        var context = new DefaultHttpContext { RequestServices = new ServiceCollection().BuildServiceProvider() };

        Action act = () => context.Resolve<Greeting>();

        act.ShouldThrow<InvalidOperationException>();
    }
}
