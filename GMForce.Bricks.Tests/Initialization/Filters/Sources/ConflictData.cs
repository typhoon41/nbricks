using GMForce.Bricks.Tests.Initialization.Filters.Outcomes;

namespace GMForce.Bricks.Tests.Initialization.Filters.Sources;

internal sealed record ConflictData(Exception Exception, ConflictOutcome Expected);
