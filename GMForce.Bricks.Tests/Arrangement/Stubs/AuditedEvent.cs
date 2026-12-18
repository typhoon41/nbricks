namespace GMForce.Bricks.Tests.Arrangement.Stubs;

internal sealed record AuditedEvent(string Template, string[] Arguments) : IDomainEvent, IAuditUser
{
    public string Name => nameof(AuditedEvent);
    public object Data => Template;

    public string Report() => Template;
    public string[] Details() => Arguments;
}
