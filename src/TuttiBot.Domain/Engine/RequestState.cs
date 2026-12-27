namespace TuttiBot.Domain.Engine;

public enum RequestState
{
    Saved,
    Sending,
    Unknown,
    Accepted,
    Succeeded,
    Failed,
    Cancelled,
    Refused,
}
