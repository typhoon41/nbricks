using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using OpenTelemetry;

namespace GMForce.Bricks.Initialization;

/// <summary>
/// Keeps health probe requests out of exported traces: a finished request to one of the probe paths is marked as not
/// recorded, so the export processors after this one skip it.
/// </summary>
internal sealed class HealthProbeFilter(params PathString[] probePaths) : BaseProcessor<Activity>
{
    private const string PathTag = "url.path";

    public override void OnEnd(Activity data)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (data.GetTagItem(PathTag) is not string path || !probePaths.Any(probe => new PathString(path).StartsWithSegments(probe,
                StringComparison.OrdinalIgnoreCase)))
        {
            return;
        }

        data.ActivityTraceFlags &= ~ActivityTraceFlags.Recorded;
    }
}
