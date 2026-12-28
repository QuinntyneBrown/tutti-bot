using TuttiBot.Application.Chat;
using TuttiBot.Application.Settings;

namespace TuttiBot.Host.Features.Diagnostics;

/// <summary>How long chat replies take, against the targets of L2-070.</summary>
public sealed class LatencyEndpoints : IEndpointModule
{
    private const int Replies = 100;

    public void MapEndpoints(IEndpointRouteBuilder routes) =>
        routes.MapGet("/api/diagnostics/latency", (IReplyTimingStore timings, ISettingStore settings) =>
        {
            var latest = timings.Latest(Replies);
            return Results.Ok(new
            {
                replies = latest.Count,
                measured = settings.Get(SettingKeys.DelayMeasured) is not null,
                medianTargetMs = 20_000,
                p95TargetMs = 60_000,
                queued = LatencyFigures.Of(latest.Select(timing => timing.QueuedMs)),
                run = LatencyFigures.Of(latest.Select(timing => timing.RunMs)),
                host = LatencyFigures.Of(latest.Select(timing => (long?)timing.HostMs)),
                total = LatencyFigures.Of(latest.Select(timing => (long?)timing.TotalMs)),
            });
        });
}
