namespace GMForce.Bricks.Tests.Initialization.Converters.Sources;

/// <summary>The value is boxed, so one row set covers both the required and the optional converter.</summary>
internal sealed record WrittenDateData(object? Value, string Expected);
