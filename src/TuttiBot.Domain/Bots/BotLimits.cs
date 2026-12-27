namespace TuttiBot.Domain.Bots;

public sealed record BotLimits(int StepsPerWakeUp = 8, int DailyCalls = 200, int HeartbeatMinutes = 5);
