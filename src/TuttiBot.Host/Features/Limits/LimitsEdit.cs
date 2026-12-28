namespace TuttiBot.Host.Features.Limits;

public sealed record LimitsEdit(
    double? StepsPerWakeUp, double? DailyCalls, double? HeartbeatMinutes, double? RunningStallMinutes, double? QueuedStallMinutes);
