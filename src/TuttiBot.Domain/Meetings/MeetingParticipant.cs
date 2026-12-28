namespace TuttiBot.Domain.Meetings;

public sealed record MeetingParticipant(Guid BotId, int Position, string? SkipReason = null);
