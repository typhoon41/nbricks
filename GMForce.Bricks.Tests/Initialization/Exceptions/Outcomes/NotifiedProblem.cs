using GMForce.Bricks.Logging.Contracts;

namespace GMForce.Bricks.Tests.Initialization.Exceptions.Outcomes;

/// <summary>The problem a client received together with who was emailed about it.</summary>
internal sealed record NotifiedProblem(ProblemOutcome Problem, string[] Recipients)
{
    internal static NotifiedProblem Of(ProblemOutcome problem, ISendEmail emailSender) =>
        new(problem, [.. Fake.GetCalls(emailSender).Select(call => call.GetArgument<string>(0) ?? string.Empty)]);
}
