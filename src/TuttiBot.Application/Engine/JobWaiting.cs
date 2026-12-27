namespace TuttiBot.Application.Engine;

public sealed record JobWaiting(string Reason, string Message, DateTimeOffset? Until);
