using System.Diagnostics;
using GMForce.Bricks.Initialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry;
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
        using var ended = new SemaphoreSlim(0);
        using var host = await StartedHost(exported, ended);

        await Request(host, ended, HealthPath, $"{HealthPath}/ready", BookingsPath);

        exported.Select(activity => activity.GetTagItem("url.path")?.ToString() ?? string.Empty).ToList().ShouldEqual([BookingsPath]);
    }

    /// <summary>Signals each ended activity once the processors before it, the exporter included, are done with it.</summary>
    private static BaseProcessor<Activity> EndSignal(SemaphoreSlim ended)
    {
        var processor = A.Fake<BaseProcessor<Activity>>();
        _ = A.CallTo(() => processor.OnEnd(A<Activity>._)).Invokes(() => ended.Release());
        return processor;
    }

    /// <remarks>The test server completes a response before ASP.NET Core ends the request's activity.</remarks>
    private static async Task Request(IHost host, SemaphoreSlim ended, params string[] paths)
    {
        using var client = host.GetTestClient();
        foreach (var path in paths)
        {
            using var response = await client.GetAsync(new Uri(path, UriKind.Relative), TestContext.CurrentContext.CancellationToken);
            _ = await ended.WaitAsync(TimeSpan.FromSeconds(10), TestContext.CurrentContext.CancellationToken);
        }

        await host.StopAsync(TestContext.CurrentContext.CancellationToken);
    }

    private static async Task<IHost> StartedHost(List<Activity> exported, SemaphoreSlim ended)
    {
        var host = new HostBuilder().ConfigureWebHost(web => web.UseTestServer()
            .ConfigureServices(services =>
            {
                _ = services.AddRouting();
                _ = services.AddOpenTelemetry().WithTracing(tracing => tracing.AddSource("Microsoft.AspNetCore")
                    .AddProcessor(new HealthProbeFilter(HealthPath))
                    .AddInMemoryExporter(exported)
                    .AddProcessor(EndSignal(ended)));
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
