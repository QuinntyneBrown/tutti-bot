using System.Text.Json;
using Microsoft.Extensions.Logging;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

/// <summary>
/// The open event streams, at most the 20 that Tutti allows (L2-030). A stream that drops is opened again in the
/// next round from the last event that was saved.
/// </summary>
public sealed partial class JobStreamSet(
    IEngineClient engine,
    EngineStatus status,
    JobReport report,
    JobUpdates updates,
    JobResultDispatcher dispatcher,
    TimeProvider clock,
    ILogger<JobStreamSet> logger)
{
    public const int Most = 20;

    private static readonly TimeSpan OutputSavedEvery = TimeSpan.FromMinutes(1);

    private readonly Dictionary<Guid, (Task Work, CancellationTokenSource Stop)> open = [];

    /// <summary>Gives the streams to running jobs first, then by priority and age. Returns the jobs without one.</summary>
    public async Task<IReadOnlyList<EngineRequest>> ShareAsync(IReadOnlyList<EngineRequest> unfinished)
    {
        // The list is oldest first, and the sort keeps that order.
        var ranked = unfinished
            .OrderByDescending(request => request.JobStatus == JobStatus.Running)
            .ThenByDescending(request => request.Body.Contains("\"priority\":\"high\"", StringComparison.Ordinal))
            .ToList();
        var chosen = ranked.Take(Most).ToDictionary(request => request.Id);
        await CloseAsync(open.Where(stream => stream.Value.Work.IsCompleted || !chosen.ContainsKey(stream.Key)).Select(stream => stream.Key));
        foreach (var request in chosen.Values.Where(request => !open.ContainsKey(request.Id)))
        {
            var stop = new CancellationTokenSource();
            open[request.Id] = (Task.Run(() => FollowAsync(request, stop.Token), CancellationToken.None), stop);
        }

        return ranked[Math.Min(Most, ranked.Count)..];
    }

    public Task CloseAllAsync() => CloseAsync(open.Keys);

    private async Task CloseAsync(IEnumerable<Guid> ids)
    {
        var closing = ids.ToList().ConvertAll(id =>
        {
            open.Remove(id, out var stream);
            stream.Stop.Cancel();
            return stream;
        });
        foreach (var (work, stop) in closing)
        {
            await work;
            stop.Dispose();
        }
    }

    private async Task FollowAsync(EngineRequest request, CancellationToken cancellation)
    {
        try
        {
            await foreach (var one in engine.FollowAsync(request.JobId!.Value, request.LastEventId, cancellation))
            {
                status.Report(EngineState.Connected);
                await TakeAsync(request, one, cancellation);
            }
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            // Another job needs the stream more, or the host stops.
        }
        catch (EngineUnavailableException failure)
        {
            status.Report(failure.State);
        }
        catch (EngineRefusedException)
        {
            // Tutti no longer lists the job for this client.
            updates.Change(request.Id, now => now with { State = RequestState.Failed, JobStatus = JobStatus.Failed });
            dispatcher.Dispatch();
        }
        catch (Exception failure)
        {
            LogFailed(logger, failure, request.Id);
        }
    }

    private async Task TakeAsync(EngineRequest request, JobEvent one, CancellationToken cancellation)
    {
        switch (one.Type)
        {
            case "status":
                using (var said = JsonDocument.Parse(one.Data))
                {
                    var job = await report.ReadAsync(request.JobId!.Value, request, said.RootElement, cancellation);
                    updates.Apply(request.Id, job, one.Id);
                }

                dispatcher.Dispatch();
                break;
            case "output":
                var at = clock.GetUtcNow();
                updates.Change(request.Id, now => at - now.LastOutputAt < OutputSavedEvery
                    ? now
                    : now with { LastOutputAt = at, LastEventId = one.Id });
                break;
            case "reset":
                // The stream starts again from the beginning. What it repeats moves nothing backwards.
                updates.Change(request.Id, now => now with { LastEventId = null });
                break;
        }
    }

    [LoggerMessage(1, LogLevel.Error, "The event stream of request {RequestId} failed and will be opened again")]
    private static partial void LogFailed(ILogger logger, Exception failure, Guid requestId);
}
