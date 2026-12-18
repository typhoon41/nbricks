using GMForce.Bricks.Initialization.Http;

namespace GMForce.Bricks.Tests;

/// <summary>FluentValidation's property name resolver is global: set once, as AddMvc does, before any fixture runs.</summary>
[SetUpFixture]
internal sealed class CamelCaseNamesSetUp
{
    [OneTimeSetUp]
    public void UseCamelCaseNames() => ValidationExtensions.UseCamelCasePropertyNames();
}
