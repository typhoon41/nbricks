namespace GMForce.Bricks.Tests.Arrangement.Fakes;

internal sealed class RecordingEventsDispatcher : IDispatchEvents
{
    private readonly List<string> _dispatched = [];

    internal IReadOnlyList<string> Dispatched => _dispatched;

    public Task Dispatch(IDomainEvent domainEvent)
    {
        _dispatched.Add(domainEvent.Name);
        return Task.CompletedTask;
    }
}
