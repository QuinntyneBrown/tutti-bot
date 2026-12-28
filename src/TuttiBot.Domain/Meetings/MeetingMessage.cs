namespace TuttiBot.Domain.Meetings;

public sealed record MeetingMessage(
    Guid Id,
    Guid MeetingId,
    Guid? BotId,
    string Sender,
    string Text,
    DateTimeOffset At,
    bool Untrusted = false);
