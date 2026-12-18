using GMForce.Bricks.Persistence.Dispatchers;

namespace GMForce.Bricks.Tests.Persistence.Dispatchers;

internal sealed class EventsStoreFixture
{
    [Test]
    public async Task PublishAddedEventsInOrder()
    {
        var dispatcher = new RecordingEventsDispatcher();
        var store = new EventsStore(dispatcher);
        store.Add(new TestDomainEvent(EventNames.Booked));
        store.Add(new TestDomainEvent(EventNames.Cancelled));

        await store.Publish();

        dispatcher.Dispatched.ShouldEqual([EventNames.Booked, EventNames.Cancelled]);
    }

    [Test]
    public async Task PublishEachEventOnce()
    {
        var dispatcher = new RecordingEventsDispatcher();
        var store = new EventsStore(dispatcher);
        store.Add(new TestDomainEvent(EventNames.Booked));
        await store.Publish();

        await store.Publish();

        dispatcher.Dispatched.ShouldEqual([EventNames.Booked]);
    }
}
