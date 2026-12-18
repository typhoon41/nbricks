namespace GMForce.Bricks.Tests.Initialization.Middlewares.Outcomes;

/// <summary>The exception a resolution ended with, if any, and what the middleware logged about it.</summary>
internal sealed record ActivationOutcome(string Failure, IReadOnlyList<string> Logged)
{
    internal static ActivationOutcome Activated => new(string.Empty, []);

    internal static ActivationOutcome Failed => new("DependencyResolutionException", ["An error occurred while executing Autofac middleware"]);
}
