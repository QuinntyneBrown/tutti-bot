using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

/// <summary>What the list of jobs shows of a request, without its prompt and output.</summary>
/// <param name="TooLarge">It was over the size limit, so it was never sent.</param>
public sealed record ListedJob(
    Guid Id, Guid BotId, string Bot, RequestPurpose Purpose, RequestState State, JobStatus Status, bool TooLarge, string? ActionKind,
    string? ActionValues, DateTimeOffset? SentAt, DateTimeOffset? StartedAt, DateTimeOffset? EndedAt, long? RunMs, string? Waiting, string? Problem)
{
    public string Title => JobTitle.Of(Purpose, ActionKind, ActionValues);

    public bool Ended => State is RequestState.Succeeded or RequestState.Failed or RequestState.Cancelled or RequestState.Refused;
}
