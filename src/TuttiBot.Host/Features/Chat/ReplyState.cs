namespace TuttiBot.Host.Features.Chat;

/// <summary>Whether a reply is still to come, and why it waits or will not come.</summary>
public sealed record ReplyState(bool Pending, ReplyReason? Reason = null, string? Detail = null)
{
    /// <summary>Set while Tutti says why it has not started: since when it has the job.</summary>
    public DateTimeOffset? QueuedSince { get; init; }
}
