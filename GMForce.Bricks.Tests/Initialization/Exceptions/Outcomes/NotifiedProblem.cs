namespace GMForce.Bricks.Tests.Initialization.Exceptions.Outcomes;

/// <summary>The problem a client received together with who was emailed about it.</summary>
internal sealed record NotifiedProblem(ProblemOutcome Problem, IReadOnlyList<string> Recipients);
