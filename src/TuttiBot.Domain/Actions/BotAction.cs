namespace TuttiBot.Domain.Actions;

public sealed record BotAction(
    Guid Id,
    Guid BotId,
    Guid WakeUpId,
    int Step,
    int Ordinal,
    string Kind,
    string Values,
    string Reason,
    ActionState State,
    bool Tainted = false)
{
    /// <summary>The owner approved the content that a handler is given.</summary>
    public bool Approved { get; init; }

    /// <summary>The files kept with it, as a handler is given them.</summary>
    public IReadOnlyList<ActionFile> Files { get; init; } = [];

    /// <summary>When it was done or failed.</summary>
    public DateTimeOffset? EndedAt { get; init; }

    /// <summary>The moves of the architecture's state diagram; there are no others (L2-035).</summary>
    public static bool Allows(ActionState from, ActionState to) => (from, to) is
        (ActionState.Proposed, ActionState.Running or ActionState.Waiting)
        or (ActionState.Waiting, ActionState.Running or ActionState.Declined or ActionState.Expired)
        or (ActionState.Running, ActionState.Done or ActionState.Failed);
}
