using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Chat;

/// <summary>
/// How long one chat reply took, in milliseconds. The queue and run times are lengths that Tutti reports, so
/// that a difference between the two clocks does not matter. They are null when a job reported no start.
/// </summary>
public sealed record ReplyTiming(Guid MessageId, Guid BotId, long? QueuedMs, long? RunMs, long HostMs, long TotalMs)
{
    public static ReplyTiming Of(Guid messageId, Guid botId, TimeSpan total, IReadOnlyList<EngineRequest> jobs)
    {
        var totalMs = Math.Max(0, (long)total.TotalMilliseconds);
        return new(
            messageId,
            botId,
            jobs.All(job => job.QueuedMs is not null) ? jobs.Sum(job => job.QueuedMs) : null,
            jobs.All(job => job.RunMs is not null) ? jobs.Sum(job => job.RunMs) : null,
            Math.Max(0, totalMs - jobs.Sum(job => job.JobMs ?? 0)),
            totalMs);
    }
}
