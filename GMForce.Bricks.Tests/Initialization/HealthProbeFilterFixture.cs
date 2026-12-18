using System.Diagnostics;
using GMForce.Bricks.Initialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry.Trace;

namespace GMForce.Bricks.Tests.Initialization;

internal sealed class HealthProbeFilterFixture
{
    private const string HealthPath = "/health";
    private const string BookingsPath = "/bookings";

    [Test]
    public async Task ExportOnlyNonProbeRequests()
    {
        var exported = new List<Activity>();
        using var host = await StartedHost(exported);

        await Request(host, HealthPath, $"{HealthPath}/ready", BookingsPath);

        exported.Select(activity => activity.GetTagItem("url.path")?.ToString() ?? string.Empty).ToList().ShouldEqual([BookingsPath]);
    }

    private static async Task Request(IHost host, params string[] paths)
    {
        using var client = host.GetTestClient();
        foreach (var path in paths)
        {
            using var _ = await client.GetAsync(new Uri(path, UriKind.Relative), TestContext.CurrentContext.CancellationToken);
        }

        await host.StopAsync(TestContext.CurrentContext.CancellationToken);
    }

    private static async Task<IHost> StartedHost(List<Activity> exported)
    {
        var host = new HostBuilder().ConfigureWebHost(web => web.UseTestServer()
            .ConfigureServices(services =>
            {
                _ = services.AddRouting();
                _ = services.AddOpenTelemetry().WithTracing(tracing => tracing.AddSource("Microsoft.AspNetCore")
                    .AddProcessor(new HealthProbeFilter(HealthPath))
                    .AddInMemoryExporter(exported));
            })
            .Configure(application => application.UseRouting().UseEndpoints(endpoints =>
            {
                _ = endpoints.MapGet($"{HealthPath}/{{**rest}}", () => Results.Ok());
                _ = endpoints.MapGet(BookingsPath, () => Results.Ok());
            }))).Build();
        await host.StartAsync(TestContext.CurrentContext.CancellationToken);
        return host;
    }
}
