namespace GMForce.Bricks.Tests.Persistence.Sources;

internal sealed record AuditData(IDomainEvent Event, List<string> Expected);
