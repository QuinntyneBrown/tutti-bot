using TuttiBot.Application.Engine;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Host.Features.Jobs;

/// <param name="Detail">Why it waits or how it ended, or null when the times say it all. It can be outside text.</param>
public sealed record JobRow(
    Guid Id, string Bot, string Kind, string Title, JobStatus Status, string? Detail, DateTimeOffset? SentAt, DateTimeOffset? StartedAt,
    DateTimeOffset? EndedAt, long? RunMs)
{
    private const int DetailLength = 200;

    public static JobRow Of(ListedJob job) => new(
        job.Id, job.Bot, KindOf(job.Purpose), job.Title, StatusOf(job), Short(DetailOf(job)), job.SentAt, job.StartedAt, job.EndedAt, job.RunMs);

    /// <summary>Until Tutti has the job, it waits here.</summary>
    private static JobStatus StatusOf(ListedJob job) => job.State switch
    {
        RequestState.Accepted => job.Status is JobStatus.Blocked or JobStatus.Running ? job.Status : JobStatus.Queued,
        RequestState.Succeeded => JobStatus.Succeeded,
        RequestState.Failed or RequestState.Refused => JobStatus.Failed,
        RequestState.Cancelled => JobStatus.Cancelled,
        _ => JobStatus.Queued,
    };

    private static string? DetailOf(ListedJob job) => job.State switch
    {
        RequestState.Unknown => "Tutti’s answer was lost",
        RequestState.Saved or RequestState.Sending => "Not sent to Tutti yet",
        RequestState.Accepted when job.Status != JobStatus.Running => job.Waiting ?? "Waiting to start",
        RequestState.Refused => job.TooLarge ? "Not sent: the job is too large" : "Tutti refused it",
        RequestState.Failed => job.Problem,
        _ => null,
    };

    private static string KindOf(RequestPurpose purpose) => purpose switch
    {
        RequestPurpose.Extract or RequestPurpose.Compare => "memory",
        RequestPurpose.General => "custom",
        _ => purpose.ToString().ToLowerInvariant(),
    };

    private static string? Short(string? text) => text is { Length: > DetailLength } ? text[..(DetailLength - 1)] + "…" : text;
}
