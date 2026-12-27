namespace TuttiBot.Domain.Engine;

/// <summary>Orders job statuses so that a repeated or replayed event moves nothing backwards.</summary>
public static class JobProgress
{
    public static bool Ended(JobStatus status) => status is JobStatus.Succeeded or JobStatus.Failed or JobStatus.Cancelled;

    public static bool Accepts(JobStatus saved, int savedAttempt, JobStatus next, int attempt) =>
        !Ended(saved) && (attempt, Rank(next)).CompareTo((savedAttempt, Rank(saved))) >= 0;

    private static int Rank(JobStatus status) => status switch
    {
        JobStatus.Blocked or JobStatus.Queued => 0,
        JobStatus.Running => 1,
        _ => 2,
    };
}
