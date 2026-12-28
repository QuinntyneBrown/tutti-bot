using System.Text.Json;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

/// <summary>What a status event or a callback says of a job. The job itself says more: its times.</summary>
public sealed class JobReport(IEngineClient engine, EngineStatus status)
{
    // Tutti waits 10 s for the answer to a callback.
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(3);

    /// <summary>The job with its times, or as <paramref name="said"/> if Tutti does not answer.</summary>
    public async Task<JobDetail> ReadAsync(Guid jobId, EngineRequest request, JsonElement said, CancellationToken cancellation)
    {
        var job = Parse(jobId, request, said);
        if (job.Status is JobStatus.Blocked or JobStatus.Queued)
        {
            return job;
        }

        using var patience = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
        patience.CancelAfter(Patience);
        try
        {
            var full = await engine.GetJobAsync(jobId, patience.Token);
            status.Report(EngineState.Connected);
            return JobProgress.Accepts(job.Status, job.Attempt, full.Status, full.Attempt) || full.Status == job.Status ? full : job;
        }
        catch (Exception failure) when (failure is EngineUnavailableException or EngineRefusedException
            || (failure is OperationCanceledException && !cancellation.IsCancellationRequested))
        {
            return job;
        }
    }

    private static JobDetail Parse(Guid jobId, EngineRequest request, JsonElement said)
    {
        string? output = null;
        string? summary = null;
        if (said.TryGetProperty("result", out var result) && result.ValueKind == JsonValueKind.Object)
        {
            output = result.TryGetProperty("output", out var value) ? value.GetRawText() : null;
            summary = result.TryGetProperty("summary", out var text) ? text.GetString() : null;
        }

        return new JobDetail(
            jobId,
            Enum.Parse<JobStatus>(said.GetProperty("status").GetString()!),
            said.TryGetProperty("attempt", out var attempt) ? attempt.GetInt32() : Math.Max(request.JobAttempt, 1),
            output,
            summary,
            said.TryGetProperty("waiting", out var waiting) ? JobWaiting.Read(waiting) : null)
        {
            StartedAt = request.StartedAt,
        };
    }
}
