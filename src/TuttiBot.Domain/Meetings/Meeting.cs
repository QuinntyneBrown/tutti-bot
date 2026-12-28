namespace TuttiBot.Domain.Meetings;

public sealed record Meeting(
    Guid Id,
    string Title,
    MeetingState State,
    DateTimeOffset StartedAt,
    DateTimeOffset? EndedAt,
    bool Untrusted,
    string? MinutesError,
    IReadOnlyList<MeetingParticipant> Participants);
