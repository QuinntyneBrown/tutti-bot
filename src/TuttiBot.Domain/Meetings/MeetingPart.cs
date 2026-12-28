namespace TuttiBot.Domain.Meetings;

public sealed record MeetingPart(Guid MeetingId, int Number, string State, string? Text);
