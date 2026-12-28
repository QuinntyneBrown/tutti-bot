using System.Text.Json;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

/// <summary>Takes in a callback whose signature was checked (L2-031). It changes only the request that it names.</summary>
public sealed class CallbackReceiver(
    ICallbackStore deliveries,
    IEngineRequestStore requests,
    JobUpdates updates,
    JobResultDispatcher dispatcher,
    IEngineClient engine,
    EngineStatus status,
    ICrashPoint crash,
    TimeProvider clock)
{
    // Tutti waits 10 s for the answer.
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(3);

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
        updates.Apply(requestId, await ReadAsync(jobId, cancellation) ?? Read(jobId, request, body));
        crash.Reach("after-callback-applied");
        deliveries.Add(deliveryId, clock.GetUtcNow());
        dispatcher.Dispatch();
    }

    /// <summary>The job itself says more than its callback: when it was created, started and ended.</summary>
    private async Task<JobDetail?> ReadAsync(Guid jobId, CancellationToken cancellation)
    {
        using var patience = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
        patience.CancelAfter(Patience);
        try
        {
            var job = await engine.GetJobAsync(jobId, patience.Token);
            status.Report(EngineState.Connected);
            return JobProgress.Ended(job.Status) ? job : null;
        }
        catch (Exception failure) when (failure is EngineUnavailableException or EngineRefusedException
            || (failure is OperationCanceledException && !cancellation.IsCancellationRequested))
        {
            return null;
        }
    }

    private static JobDetail Read(Guid jobId, EngineRequest request, JsonElement body)
    {
        string? output = null;
        string? summary = null;
        if (body.TryGetProperty("result", out var result) && result.ValueKind == JsonValueKind.Object)
        {
            output = result.TryGetProperty("output", out var value) ? value.GetRawText() : null;
            summary = result.TryGetProperty("summary", out var said) ? said.GetString() : null;
        }

        var status = Enum.Parse<JobStatus>(body.GetProperty("status").GetString()!);
        return new JobDetail(jobId, status, Math.Max(request.JobAttempt, 1), output, summary, null)
        {
            StartedAt = request.StartedAt,
        };
    }
}
