using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

/// <summary>
/// Follows each unfinished job until it ends, also after a restart, then has it handled (L2-030, L2-061). Jobs
/// beyond the streams that Tutti allows are read in rounds.
/// </summary>
public sealed class EngineFollower(
    IEngineRequestStore requests,
    IEngineClient engine,
    EngineStatus status,
    JobStreamSet streams,
    JobUpdates updates,
    JobResultDispatcher dispatcher,
    TimeProvider clock)
{
    // A job's list entry has no waiting reason, so each job is also read by itself.
    private static readonly TimeSpan ReadEvery = TimeSpan.FromSeconds(20);

    private readonly Dictionary<Guid, DateTimeOffset> readAt = [];

    public async Task FollowAsync(CancellationToken cancellation)
    {
        var rest = await streams.ShareAsync(requests.Accepted());
        if (rest.Count > 0)
        {
            try
            {
                await ReadAsync(rest, cancellation);
            }
            catch (EngineUnavailableException failure)
            {
                status.Report(failure.State);
            }
        }

        foreach (var gone in readAt.Keys.Except(rest.Select(request => request.Id)).ToList())
        {
            readAt.Remove(gone);
        }

        dispatcher.Dispatch();
    }

    public Task CloseAsync() => streams.CloseAllAsync();

    private async Task ReadAsync(IReadOnlyList<EngineRequest> rest, CancellationToken cancellation)
    {
        var listed = (await engine.ListActiveAsync(cancellation)).ToDictionary(job => job.JobId, job => job.Status);
        status.Report(EngineState.Connected);
        foreach (var request in rest)
        {
            var now = clock.GetUtcNow();
            if (listed.TryGetValue(request.JobId!.Value, out var seen) && seen == request.JobStatus
                && readAt.TryGetValue(request.Id, out var last) && now - last < ReadEvery)
            {
                continue;
            }

            try
            {
                updates.Apply(request.Id, await engine.GetJobAsync(request.JobId!.Value, cancellation));
                readAt[request.Id] = now;
            }
            catch (EngineRefusedException)
            {
                // Tutti no longer lists the job for this client.
                updates.Change(request.Id, saved => saved with { State = RequestState.Failed, JobStatus = JobStatus.Failed });
            }
        }
    }
}
