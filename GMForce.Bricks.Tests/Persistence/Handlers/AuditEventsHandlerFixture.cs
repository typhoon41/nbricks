using GMForce.Bricks.Persistence.Handlers;
using GMForce.Bricks.Tests.Persistence.Sources;
using Microsoft.Extensions.Logging.Testing;

namespace GMForce.Bricks.Tests.Persistence.Handlers;

internal sealed class AuditEventsHandlerFixture
{
    [TestCaseSource(typeof(AuditSource), nameof(AuditSource.Cases))]
    public async Task LogOnlyAuditedEvents(AuditData row)
    {
        var logger = new FakeLogger<AuditEventsHandler>();

        await new AuditEventsHandler(logger).Handle(row.Event, TestContext.CurrentContext.CancellationToken);

        logger.Collector.GetSnapshot().Select(record => $"{record.Level}: {record.Message}").ToList().ShouldEqual(row.Expected);
    }
}
