using GMForce.Bricks.Tests.Initialization.Exceptions.Outcomes;
using Microsoft.Extensions.Hosting;

namespace GMForce.Bricks.Tests.Initialization.Exceptions.Sources;

/// <summary>Only Development shows the message, and only outside it is the developer emailed.</summary>
internal static class EnvironmentSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new EnvironmentData(Environments.Production,
            new NotifiedProblem(ProblemOutcome.Unexpected(string.Empty), [Emails.Developer]))).SetArgDisplayNames("production"),
        new TestCaseData(new EnvironmentData(Environments.Development,
            new NotifiedProblem(ProblemOutcome.Unexpected("The database is unreachable."), []))).SetArgDisplayNames("development"),
    ];
}
