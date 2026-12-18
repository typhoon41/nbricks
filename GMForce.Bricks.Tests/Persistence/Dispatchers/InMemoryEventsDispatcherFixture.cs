using GMForce.Bricks.Persistence.Dispatchers;
using GMForce.Bricks.Persistence.Dispatchers.Storage;

namespace GMForce.Bricks.Tests.Persistence.Dispatchers;

internal sealed class InMemoryEventsDispatcherFixture
{
    [Test]
    public async Task QueueDispatchedEvent()
    {
        var storage = new InMemoryStorage();
        await new InMemoryEventsDispatcher(storage).Dispatch(new TestDomainEvent(EventNames.Booked));

        var queued = await storage.Dequeue(TestContext.CurrentContext.CancellationToken);

        queued.ShouldEqual<IDomainEvent>(new TestDomainEvent(EventNames.Booked));
    }
}
