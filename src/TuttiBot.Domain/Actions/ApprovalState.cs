namespace TuttiBot.Domain.Actions;

/// <summary>A request is answered once: every state but Pending is final.</summary>
public enum ApprovalState
{
    Pending,
    Approved,
    Declined,
    Expired,

    /// <summary>The content changed after it was shown, and a new request replaced this one.</summary>
    Superseded,
}
