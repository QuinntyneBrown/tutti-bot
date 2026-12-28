namespace TuttiBot.Host.Features.Limits;

/// <param name="ReachedAt">When the bot took its last call of the day, or null while it has some left.</param>
/// <param name="Held">The wake-ups that wait for midnight.</param>
public sealed record LimitsView(
    int StepsPerWakeUp, int DailyCalls, int HeartbeatMinutes, int RunningStallMinutes, int QueuedStallMinutes, int Used,
    DateTimeOffset? ReachedAt, int Held);
