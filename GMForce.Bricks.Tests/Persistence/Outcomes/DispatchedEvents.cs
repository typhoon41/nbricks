namespace GMForce.Bricks.Tests.Persistence.Outcomes;

/// <summary>The names of the events a faked dispatcher received, in order.</summary>
internal sealed record DispatchedEvents(params string[] Names)
{
    internal static DispatchedEvents By(IDispatchEvents dispatcher) =>
        new([.. Fake.GetCalls(dispatcher).Select(call => call.GetArgument<IDomainEvent>(0)?.Name ?? string.Empty)]);
}
