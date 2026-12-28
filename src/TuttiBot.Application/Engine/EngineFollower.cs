using TuttiBot.Application.Changes;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

/// <summary>Reads each unfinished job until it ends, also after a restart, then has it handled (L2-030, L2-061).</summary>
public sealed class EngineFollower(
    IEngineRequestStore requests,
    IEngineClient engine,
    EngineStatus status,
    JobResultDispatcher dispatcher,
    ChangeFeed changes)
{
    public async Task FollowAsync(CancellationToken cancellation)
    {
        foreach (var request in requests.Accepted())
        {
            try
            {
                var job = await engine.GetJobAsync(request.JobId!.Value, cancellation);
                status.Report(EngineState.Connected);
                Apply(request, job);
            }
            catch (EngineUnavailableException failure)
            {
                status.Report(failure.State);
                break;
            }
            catch (EngineRefusedException)
            {
                // Tutti no longer lists the job for this client.
                requests.Save(request with { State = RequestState.Failed, JobStatus = JobStatus.Failed });
            }
        }

        dispatcher.Dispatch();
    }

    private static long? Length(DateTimeOffset? from, DateTimeOffset? to) => (long?)(to - from)?.TotalMilliseconds;

    private void Apply(EngineRequest request, JobDetail job)
    {
        if (!JobProgress.Accepts(request.JobStatus, request.JobAttempt, job.Status, job.Attempt))
        {
            return;
        }

        var state = job.Status switch
        {
            JobStatus.Succeeded => RequestState.Succeeded,
            JobStatus.Failed => RequestState.Failed,
            JobStatus.Cancelled => RequestState.Cancelled,
            _ => RequestState.Accepted,
        };
        var result = job.Output;
        if (state == RequestState.Succeeded && !dispatcher.Fits(request.Purpose, result))
        {
            (state, result) = (RequestState.Failed, null);
        }

        var next = request with
        {
            State = state,
            JobStatus = job.Status,
            JobAttempt = job.Attempt,
            WaitingMessage = job.Waiting?.Message,
            Result = result,
            Problem = state is RequestState.Failed or RequestState.Cancelled ? job.Summary : null,
            StartedAt = job.StartedAt,
            QueuedMs = Length(job.CreatedAt, job.StartedAt),
            RunMs = Length(job.StartedAt, job.CompletedAt),
            JobMs = Length(job.CreatedAt, job.CompletedAt),
        };
        if (next == request)
        {
            return;
        }

        requests.Save(next);
        changes.Publish("work", request.BotId);
    }
}
