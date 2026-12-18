namespace GMForce.Bricks.Tests.Initialization.Converters.Sources;

/// <summary>A boxed DateOnly? loses its nullability, so the optional converter is reached through a property.</summary>
internal sealed record OptionalDate(DateOnly? Value);
