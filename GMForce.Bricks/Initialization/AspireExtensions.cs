using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace GMForce.Bricks.Initialization;

[ExcludeFromCodeCoverage]
internal static class AspireExtensions
{
    private const string LiveTag = "live";
    private const string OtlpEndpointSetting = "OTEL_EXPORTER_OTLP_ENDPOINT";
    private static readonly PathString HealthEndpointPath = "/health";
    private static readonly PathString AlivenessEndpointPath = "/alive";

    /// <summary>ASP.NET Core and HttpClient trace and measure natively in .NET 11: no instrumentation packages.</summary>
    private static readonly string[] TracingSources = ["Microsoft.AspNetCore", "System.Net.Http"];
    private static readonly string[] Meters =
        ["Microsoft.AspNetCore.Hosting", "Microsoft.AspNetCore.Server.Kestrel", "System.Net.Http", "System.Runtime"];

    extension(IHostApplicationBuilder builder)
    {
        internal void UseAspireServiceDiscovery()
        {
            var telemetry = builder.Services.AddOpenTelemetry()
                .WithMetrics(metrics => metrics.AddMeter(Meters))
                .WithTracing(tracing => tracing.AddSource(builder.Environment.ApplicationName)
                    .AddSource(TracingSources)
                    .AddProcessor(new HealthProbeFilter(HealthEndpointPath, AlivenessEndpointPath)));
            if (!string.IsNullOrWhiteSpace(builder.Configuration[OtlpEndpointSetting]))
            {
                _ = telemetry.UseOtlpExporter();
            }

            _ = builder.Services.AddHealthChecks().AddCheck("self", () => HealthCheckResult.Healthy(), [LiveTag]);
            _ = builder.Services.AddServiceDiscovery();
            _ = builder.Services.ConfigureHttpClientDefaults(http =>
            {
                _ = http.AddStandardResilienceHandler();
                _ = http.AddServiceDiscovery();
            });
        }
    }

    extension(WebApplication application)
    {
        /// <summary>
        /// Health endpoints have security implications outside Development (https://aka.ms/dotnet/aspire/healthchecks).
        /// Every check must pass for <c>/health</c>; only those tagged "live" for <c>/alive</c>.
        /// </summary>
        internal WebApplication MapDefaultEndpoints()
        {
            if (!application.Environment.IsDevelopment())
            {
                return application;
            }

            _ = application.MapHealthChecks(HealthEndpointPath).DisableHttpMetrics();
            _ = application.MapHealthChecks(AlivenessEndpointPath, new HealthCheckOptions
            {
                Predicate = registration => registration.Tags.Contains(LiveTag)
            }).DisableHttpMetrics();
            return application;
        }
    }
}
