namespace TuttiBot.Domain.Diagnostics;

public sealed record DiagnosticLogEntry(
    long Id,
    DateTimeOffset At,
    string Level,
    string Message,
    Guid? BotId = null,
    Guid? WakeUpId = null,
    Guid? ActionId = null,
    Guid? JobId = null);
