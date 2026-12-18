using Autofac;
using GMForce.Bricks.Initialization.Middlewares;
using GMForce.Bricks.Tests.Initialization.Middlewares.Outcomes;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;

namespace GMForce.Bricks.Tests.Initialization.Middlewares;

internal sealed class AutofacExceptionMiddlewareFixture
{
    [Test]
    public void LogFailedActivation()
    {
        var logger = new FakeLogger<AutofacExceptionMiddleware>();
        using var container = Container(logger, _ => throw new InvalidOperationException("The connection string is missing."));

        var failure = Failure.Of(() => container.Resolve<ResolvedComponent>());

        new ActivationOutcome(failure, logger.Collector.GetSnapshot().Select(record => record.Message).ToList())
            .ShouldEqual(ActivationOutcome.Failed);
    }

    [Test]
    public void ActivateWithoutLogging()
    {
        var logger = new FakeLogger<AutofacExceptionMiddleware>();
        using var container = Container(logger, _ => new ResolvedComponent());

        var failure = Failure.Of(() => container.Resolve<ResolvedComponent>());

        new ActivationOutcome(failure, logger.Collector.GetSnapshot().Select(record => record.Message).ToList())
            .ShouldEqual(ActivationOutcome.Activated);
    }

    private static IContainer Container(FakeLogger<AutofacExceptionMiddleware> logger, Func<IComponentContext, ResolvedComponent> activator)
    {
        var builder = new ContainerBuilder();
        _ = builder.RegisterInstance(logger).As<ILogger<AutofacExceptionMiddleware>>();
        _ = builder.Register(activator).ConfigurePipeline(pipeline => pipeline.Use(new AutofacExceptionMiddleware()));
        return builder.Build();
    }
}
