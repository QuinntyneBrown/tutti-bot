using TuttiBot.Application.Changes;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

/// <summary>
/// The one way in which a sent request changes. Tutti's answer, its streams and its callbacks arrive side by side,
/// so each change is made on the request as it is saved now, and an ended request never changes.
/// </summary>
public sealed class JobUpdates(IEngineRequestStore requests, JobResultDispatcher dispatcher, ChangeFeed changes)
{
    private readonly Lock one = new();

    public void Change(Guid requestId, Func<EngineRequest, EngineRequest> change)
    {
        lock (one)
        {
            if (requests.Find(requestId) is { Ended: false } saved && change(saved) is { } next && next != saved)
            {
                requests.Save(next);
                if (next with { LastEventId = saved.LastEventId, LastOutputAt = saved.LastOutputAt } != saved)
                {
                    changes.Publish("work", saved.BotId);
                }
            }
        }
    }

    /// <summary>
    /// Saves what Tutti reports of the job, unless it is older than what is saved. <paramref name="eventId"/> is the
    /// event of the job's stream that reported it, saved with it.
    /// </summary>
    public void Apply(Guid requestId, JobDetail job, string? eventId = null) => Change(requestId, request =>
    {
        if (!JobProgress.Accepts(request.JobStatus, request.JobAttempt, job.Status, job.Attempt))
        {
            return request with { LastEventId = eventId ?? request.LastEventId };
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

        return request with
        {
            State = state,
            JobStatus = job.Status,
            JobAttempt = job.Attempt,
            WaitingMessage = job.Waiting?.Message,
            WaitingReason = job.Waiting?.Reason,
            WaitingUntil = job.Waiting?.Until,
            Result = result,
            Problem = state is RequestState.Failed or RequestState.Cancelled ? job.Summary : null,
            StartedAt = job.StartedAt,
            LastEventId = eventId ?? request.LastEventId,
            QueuedMs = Length(job.CreatedAt, job.StartedAt),
            RunMs = Length(job.StartedAt, job.CompletedAt),
            JobMs = Length(job.CreatedAt, job.CompletedAt),
        };
    });

    private static long? Length(DateTimeOffset? from, DateTimeOffset? to) => (long?)(to - from)?.TotalMilliseconds;
}
