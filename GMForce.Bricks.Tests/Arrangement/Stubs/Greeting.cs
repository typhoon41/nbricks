namespace GMForce.Bricks.Tests.Arrangement.Stubs;

internal sealed record Greeting(string Value)
{
    internal static Greeting Hello => new("hello");
}
