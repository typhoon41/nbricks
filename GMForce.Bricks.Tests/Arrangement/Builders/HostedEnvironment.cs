using Microsoft.AspNetCore.Hosting;

namespace GMForce.Bricks.Tests.Arrangement.Builders;

internal static class HostedEnvironment
{
    internal static IWebHostEnvironment Named(string name)
    {
        var environment = A.Fake<IWebHostEnvironment>();
        environment.EnvironmentName = name;
        return environment;
    }
}
