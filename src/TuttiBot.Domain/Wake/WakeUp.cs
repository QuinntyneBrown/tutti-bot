namespace TuttiBot.Domain.Wake;

public sealed record WakeUp(
    Guid Id,
    Guid BotId,
    WakeOrigin Origin,
    WakeState State,
    string DedupeKey,
    DateTimeOffset CreatedAt,
    Guid? MessageId = null,
    int StepCount = 0,
    bool More = true,
    bool Tainted = false,
    HeldReason? HeldReason = null,
    DateOnly? HeldOn = null)
{
    /// <summary>What the checks found, for a wake-up that they raised.</summary>
    public IReadOnlyList<DetectedChange> Changes { get; init; } = [];
}
