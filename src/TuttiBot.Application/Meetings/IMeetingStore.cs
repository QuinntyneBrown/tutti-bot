using TuttiBot.Domain.Meetings;

namespace TuttiBot.Application.Meetings;

public interface IMeetingStore
{
    void Create(Meeting meeting);
    Meeting? Find(Guid id);
    IReadOnlyList<Meeting> List();
    void AddMessage(MeetingMessage message);
    IReadOnlyList<MeetingMessage> Transcript(Guid meetingId);
    void SetState(Guid meetingId, MeetingState state, DateTimeOffset? endedAt = null, bool? untrusted = null, string? minutesError = null);
    void SetSkipReason(Guid meetingId, Guid botId, string? reason);
    void SavePart(MeetingPart part);
    IReadOnlyList<MeetingPart> Parts(Guid meetingId);
    void SaveMinutes(Minutes minutes);
    Minutes? FindMinutes(Guid meetingId);
    IReadOnlyList<Minutes> AllMinutes();
    void SetParticipantPartState(Guid meetingId, Guid botId, int partNumber, string state);
    string? ParticipantPartState(Guid meetingId, Guid botId, int partNumber);
    void SaveParticipantMemory(Guid botId, string text, DateTimeOffset at);
}
