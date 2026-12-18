using GMForce.Bricks.Tests.Initialization.Filters.Outcomes;

namespace GMForce.Bricks.Tests.Initialization.Filters.Sources;

internal static class ConflictSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new ConflictData(new SlotTakenConflict(), ConflictOutcome.Conflict)).SetArgDisplayNames("domainConflict"),
        new TestCaseData(new ConflictData(new InvalidOperationException(), ConflictOutcome.Untouched)).SetArgDisplayNames("otherException"),
    ];
}
