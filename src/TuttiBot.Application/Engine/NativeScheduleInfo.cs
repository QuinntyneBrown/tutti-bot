namespace TuttiBot.Application.Engine;

public sealed record NativeScheduleInfo(Guid Id, string Name, string Cron, string Prompt);
