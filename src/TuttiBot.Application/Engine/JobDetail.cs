using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

/// <summary>One job as Tutti reports it. <see cref="Output"/> is the raw JSON of <c>result.output</c>.</summary>
public sealed record JobDetail(Guid JobId, JobStatus Status, int Attempt, string? Output, string? Summary, JobWaiting? Waiting)
{
    public DateTimeOffset? CreatedAt { get; init; }

    public DateTimeOffset? StartedAt { get; init; }

    public DateTimeOffset? CompletedAt { get; init; }
}
