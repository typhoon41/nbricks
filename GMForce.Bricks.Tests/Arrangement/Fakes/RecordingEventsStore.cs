namespace GMForce.Bricks.Tests.Arrangement.Fakes;

internal sealed class RecordingEventsStore : IStoreEvents
{
    internal int Publications { get; private set; }

    public void Add(IDomainEvent domainEvent)
    {
    }

    public Task Publish()
    {
        Publications++;
        return Task.CompletedTask;
    }
}
