using System.Text.Json;
using TuttiBot.Application.Engine;

namespace TuttiBot.Application.Tests;

/// <summary>Records what it is sent. The first replies can be lost, as when the connection breaks.</summary>
internal sealed class ScriptedEngine : IEngineClient
{
    public List<(string Body, string Key)> Sent { get; } = [];

    public int LostReplies { get; set; }

    public Task<CreatedJob> CreateJobAsync(string body, string key, CancellationToken cancellation)
    {
        Sent.Add((body, key));
        return LostReplies-- > 0
            ? throw new EngineUnavailableException("The reply was lost")
            : Task.FromResult(new CreatedJob(Guid.NewGuid(), Sent.Count > 1, null));
    }

    public static JsonElement Draft(string body) => JsonDocument.Parse(body).RootElement;

    public Task<EngineClientInfo> CheckClientAsync(Uri address, string token, CancellationToken cancellation) =>
        throw new NotSupportedException();

    public Task<EngineClientInfo> GetClientAsync(CancellationToken cancellation) => throw new NotSupportedException();

    public Task<IReadOnlyList<JobSummary>> FindJobsAsync(string query, CancellationToken cancellation) => throw new NotSupportedException();

    public Task<JobDetail> GetJobAsync(Guid jobId, CancellationToken cancellation) => throw new NotSupportedException();

    public Task<IReadOnlyList<JobSummary>> ListActiveAsync(CancellationToken cancellation) => throw new NotSupportedException();

    public Task CancelJobAsync(Guid jobId, CancellationToken cancellation) => throw new NotSupportedException();

    public Task<NativeScheduleInfo> CreateScheduleAsync(NativeScheduleSpec spec, CancellationToken cancellation) =>
        throw new NotSupportedException();

    public Task<IReadOnlyList<NativeScheduleInfo>> ListSchedulesAsync(CancellationToken cancellation) =>
        throw new NotSupportedException();

    public Task DeleteScheduleAsync(Guid scheduleId, CancellationToken cancellation) =>
        throw new NotSupportedException();

    public Task<NativeWorkflowInfo> CreateWorkflowAsync(NativeWorkflowSpec spec, CancellationToken cancellation) =>
        throw new NotSupportedException();

    public Task<IReadOnlyList<NativeWorkflowInfo>> ListWorkflowsAsync(CancellationToken cancellation) =>
        throw new NotSupportedException();

    public Task DeleteWorkflowAsync(Guid workflowId, CancellationToken cancellation) =>
        throw new NotSupportedException();

    public IAsyncEnumerable<JobEvent> FollowAsync(Guid jobId, string? lastEventId, CancellationToken cancellation) =>
        throw new NotSupportedException();
}
