namespace TuttiBot.Domain.Engine;

/// <summary>One job the host intends to create: everything a retry needs, saved before the first send.</summary>
public sealed record EngineRequest(
    Guid Id,
    Guid BotId,
    RequestPurpose Purpose,
    string Body,
    string Key,
    RequestState State,
    Guid? WakeUpId,
    int? Step,
    int Attempt,
    Guid? JobId = null,
    DateTimeOffset? FirstSentAt = null,
    DateTimeOffset? NextTryAt = null,
    int SendFailures = 0,
    JobStatus JobStatus = JobStatus.Queued,
    int JobAttempt = 0,
    string? WaitingMessage = null,
    string? Result = null)
{
    public Guid? ActionId { get; init; }

    public Guid? ConversationId { get; init; }

    public Guid? BatchId { get; init; }

    /// <summary>The request whose invalid answer this one asks for again.</summary>
    public Guid? RetryOf { get; init; }

    public bool Ended => State is RequestState.Succeeded or RequestState.Failed or RequestState.Cancelled or RequestState.Refused;
}
