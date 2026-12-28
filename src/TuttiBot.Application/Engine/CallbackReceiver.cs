using System.Text.Json;
using TuttiBot.Application.Recovery;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

/// <summary>Takes in a callback whose signature was checked (L2-031). It changes only the request that it names.</summary>
public sealed class CallbackReceiver(
    ICallbackStore deliveries,
    IEngineRequestStore requests,
    JobUpdates updates,
    JobResultDispatcher dispatcher,
    JobReport report,
    ICrashPoint crash,
    TimeProvider clock)
{
    public async Task ReceiveAsync(Guid requestId, Guid deliveryId, JsonElement body, CancellationToken cancellation)
    {
        var jobId = body.GetProperty("jobId").GetGuid();
        if (deliveries.Handled(deliveryId) || requests.Find(requestId) is not { } request || (request.JobId ?? jobId) != jobId)
        {
            return;
        }

        // The callback can overtake Tutti's answer to the request that created the job.
        updates.Change(requestId, now => now.JobId is null
            ? now with { State = RequestState.Accepted, JobId = jobId, NextTryAt = null }
            : now);
        updates.Apply(requestId, await report.ReadAsync(jobId, request, body, cancellation));
        crash.Reach(CrashPoints.AfterCallbackApplied);
        deliveries.Add(deliveryId, clock.GetUtcNow());
        dispatcher.Dispatch();
    }
}
