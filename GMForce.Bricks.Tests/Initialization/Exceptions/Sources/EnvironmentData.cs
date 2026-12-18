using GMForce.Bricks.Tests.Initialization.Exceptions.Outcomes;

namespace GMForce.Bricks.Tests.Initialization.Exceptions.Sources;

internal sealed record EnvironmentData(TestEnvironment Environment, NotifiedProblem Expected);
