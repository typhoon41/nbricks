using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;

namespace GMForce.Bricks.Tests.Arrangement.Fakes;

internal sealed class TestEnvironment(string environmentName) : IWebHostEnvironment
{
    internal static TestEnvironment Production => new(Environments.Production);
    internal static TestEnvironment Development => new(Environments.Development);

    public string EnvironmentName { get; set; } = environmentName;
    public string ApplicationName { get; set; } = "GMForce.Bricks.Tests";
    public string WebRootPath { get; set; } = string.Empty;
    public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
    public string ContentRootPath { get; set; } = string.Empty;
    public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();

    public override string ToString() => EnvironmentName;
}
