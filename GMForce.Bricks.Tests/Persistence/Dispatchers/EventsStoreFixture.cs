using GMForce.Bricks.Persistence.Dispatchers;
using GMForce.Bricks.Tests.Persistence.Outcomes;

namespace GMForce.Bricks.Tests.Persistence.Dispatchers;

internal sealed class EventsStoreFixture
{
    [Test]
    public async Task PublishAddedEventsInOrder()
    {
        var dispatcher = A.Fake<IDispatchEvents>();
        var store = new EventsStore(dispatcher);
        store.Add(new TestDomainEvent(EventNames.Booked));
        store.Add(new TestDomainEvent(EventNames.Cancelled));

        await store.Publish();

        DispatchedEvents.By(dispatcher).ShouldEqual(new DispatchedEvents(EventNames.Booked, EventNames.Cancelled));
    }

    [Test]
    public async Task PublishEachEventOnce()
    {
        var dispatcher = A.Fake<IDispatchEvents>();
        var store = new EventsStore(dispatcher);
        store.Add(new TestDomainEvent(EventNames.Booked));
        await store.Publish();

        await store.Publish();

        DispatchedEvents.By(dispatcher).ShouldEqual(new DispatchedEvents(EventNames.Booked));
    }
}
