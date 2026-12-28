using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

/// <summary>Reads each unfinished job until it ends, also after a restart, then has it handled (L2-030, L2-061).</summary>
public sealed class EngineFollower(
    IEngineRequestStore requests,
    IEngineClient engine,
    EngineStatus status,
    JobUpdates updates,
    JobResultDispatcher dispatcher)
{
    public async Task FollowAsync(CancellationToken cancellation)
    {
        foreach (var request in requests.Accepted())
        {
            try
            {
                var job = await engine.GetJobAsync(request.JobId!.Value, cancellation);
                status.Report(EngineState.Connected);
                updates.Apply(request.Id, job);
            }
            catch (EngineUnavailableException failure)
            {
                status.Report(failure.State);
                break;
            }
            catch (EngineRefusedException)
            {
                // Tutti no longer lists the job for this client.
                updates.Change(request.Id, now => now with { State = RequestState.Failed, JobStatus = JobStatus.Failed });
            }
        }

        dispatcher.Dispatch();
    }
}
