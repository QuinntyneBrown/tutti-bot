namespace TuttiBot.Host.Features.Meetings;

public sealed record StartMeetingRequest(string Title, IReadOnlyList<Guid> BotIds);
