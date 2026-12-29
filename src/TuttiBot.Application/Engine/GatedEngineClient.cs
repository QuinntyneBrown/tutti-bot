using System.Runtime.CompilerServices;

namespace TuttiBot.Application.Engine;

/// <summary>Asks the gate before each call to Tutti and tells it what the call showed.</summary>
public sealed class GatedEngineClient(IEngineClient inner, EngineGate gate) : IEngineClient
{
    public Task<EngineClientInfo> GetClientAsync(CancellationToken cancellation) =>
        CallAsync(() => inner.GetClientAsync(cancellation));

    /// <summary>The one call that a closed gate lets through: the owner asked for it, with a token to try.</summary>
    public Task<EngineClientInfo> CheckClientAsync(Uri address, string token, CancellationToken cancellation) =>
        inner.CheckClientAsync(address, token, cancellation);

    public Task<CreatedJob> CreateJobAsync(string body, string key, CancellationToken cancellation) =>
        CallAsync(() => inner.CreateJobAsync(body, key, cancellation));

    public Task<IReadOnlyList<JobSummary>> FindJobsAsync(string query, CancellationToken cancellation) =>
        CallAsync(() => inner.FindJobsAsync(query, cancellation));

    public Task<JobDetail> GetJobAsync(Guid jobId, CancellationToken cancellation) =>
        CallAsync(() => inner.GetJobAsync(jobId, cancellation));

    public Task<IReadOnlyList<JobSummary>> ListActiveAsync(CancellationToken cancellation) =>
        CallAsync(() => inner.ListActiveAsync(cancellation));

    public Task CancelJobAsync(Guid jobId, CancellationToken cancellation) =>
        CallAsync(async () =>
        {
            await inner.CancelJobAsync(jobId, cancellation);
            return true;
        });

    public Task<NativeScheduleInfo> CreateScheduleAsync(NativeScheduleSpec spec, CancellationToken cancellation) =>
        CallAsync(() => inner.CreateScheduleAsync(spec, cancellation));

    public Task<IReadOnlyList<NativeScheduleInfo>> ListSchedulesAsync(CancellationToken cancellation) =>
        CallAsync(() => inner.ListSchedulesAsync(cancellation));

    public Task DeleteScheduleAsync(Guid scheduleId, CancellationToken cancellation) =>
        CallAsync(async () =>
        {
            await inner.DeleteScheduleAsync(scheduleId, cancellation);
            return true;
        });

    public Task<NativeWorkflowInfo> CreateWorkflowAsync(NativeWorkflowSpec spec, CancellationToken cancellation) =>
        CallAsync(() => inner.CreateWorkflowAsync(spec, cancellation));

    public Task<IReadOnlyList<NativeWorkflowInfo>> ListWorkflowsAsync(CancellationToken cancellation) =>
        CallAsync(() => inner.ListWorkflowsAsync(cancellation));

    public Task DeleteWorkflowAsync(Guid workflowId, CancellationToken cancellation) =>
        CallAsync(async () =>
        {
            await inner.DeleteWorkflowAsync(workflowId, cancellation);
            return true;
        });

    public async IAsyncEnumerable<JobEvent> FollowAsync(
        Guid jobId, string? lastEventId, [EnumeratorCancellation] CancellationToken cancellation)
    {
        gate.Check();
        var token = gate.Token;
        await using var events = inner.FollowAsync(jobId, lastEventId, cancellation).GetAsyncEnumerator(cancellation);
        while (await WatchAsync(() => events.MoveNextAsync().AsTask(), token))
        {
            yield return events.Current;
        }
    }

    private Task<T> CallAsync<T>(Func<Task<T>> call)
    {
        gate.Check();
        return WatchAsync(call, gate.Token);
    }

    private async Task<T> WatchAsync<T>(Func<Task<T>> call, int token)
    {
        try
        {
            return await call();
        }
        catch (EngineUnavailableException failure)
        {
            gate.Learn(failure, token);
            throw;
        }
    }
}
