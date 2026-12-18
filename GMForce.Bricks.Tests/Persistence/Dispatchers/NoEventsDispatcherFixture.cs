using GMForce.Bricks.Persistence.Dispatchers;

namespace GMForce.Bricks.Tests.Persistence.Dispatchers;

internal sealed class NoEventsDispatcherFixture
{
    [Test]
    public void DiscardEventsAtOnce()
    {
        var dispatch = new NoEventsDispatcher().Dispatch(new TestDomainEvent(EventNames.Booked));

        dispatch.IsCompletedSuccessfully.ShouldEqual(true);
    }
}
