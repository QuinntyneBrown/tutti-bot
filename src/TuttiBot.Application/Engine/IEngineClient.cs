namespace TuttiBot.Application.Engine;

/// <summary>The only way to Tutti, over its documented client API (L2-027).</summary>
public interface IEngineClient
{
    Task<EngineClientInfo> GetClientAsync(CancellationToken cancellation);

    /// <summary>The same, with an address and token that are not saved yet.</summary>
    Task<EngineClientInfo> CheckClientAsync(Uri address, string token, CancellationToken cancellation);

    Task<CreatedJob> CreateJobAsync(string body, string key, CancellationToken cancellation);

    Task<IReadOnlyList<JobSummary>> FindJobsAsync(string query, CancellationToken cancellation);

    Task<JobDetail> GetJobAsync(Guid jobId, CancellationToken cancellation);

    Task<IReadOnlyList<JobSummary>> ListActiveAsync(CancellationToken cancellation);

    Task CancelJobAsync(Guid jobId, CancellationToken cancellation);

    IAsyncEnumerable<JobEvent> FollowAsync(Guid jobId, string? lastEventId, CancellationToken cancellation);
}
