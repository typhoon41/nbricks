namespace GMForce.Bricks.Tests.Arrangement.Stubs;

internal sealed record TestDomainEvent(string Name) : IDomainEvent
{
    public object Data => Name;
}
