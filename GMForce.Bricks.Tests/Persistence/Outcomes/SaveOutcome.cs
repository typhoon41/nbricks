namespace GMForce.Bricks.Tests.Persistence.Outcomes;

/// <summary>The changes a save reported and the rows the database holds afterwards.</summary>
internal sealed record SaveOutcome(int ReportedChanges, int StoredRows);
