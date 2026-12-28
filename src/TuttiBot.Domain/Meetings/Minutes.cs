namespace TuttiBot.Domain.Meetings;

public sealed record Minutes(Guid MeetingId, string Text, DateOnly Date, bool Untrusted = false);
