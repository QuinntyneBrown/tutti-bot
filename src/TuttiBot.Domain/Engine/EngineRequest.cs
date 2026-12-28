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

    /// <summary>Counts the prompts built again for the same attempt because the owner deleted something they held.</summary>
    public int Rebuild { get; init; }

    /// <summary>The owner deleted something its prompt held, so its answer is never used.</summary>
    public bool Withdrawn { get; init; }

    /// <summary>Tutti's code for why no computer takes the job, such as <c>missing-capabilities</c>.</summary>
    public string? WaitingReason { get; init; }

    /// <summary>When Tutti expects that to end, if it knows.</summary>
    public DateTimeOffset? WaitingUntil { get; init; }

    /// <summary>What Tutti says of a job that did not succeed. An agent can have written it, so it is outside text.</summary>
    public string? Problem { get; init; }

    /// <summary>How long the ended job waited, as Tutti reports it. Null if it reported no start.</summary>
    public long? QueuedMs { get; init; }

    public long? RunMs { get; init; }

    /// <summary>From the job's creation to its end.</summary>
    public long? JobMs { get; init; }

    /// <summary>When a computer took the job, as Tutti reports it.</summary>
    public DateTimeOffset? StartedAt { get; init; }

    /// <summary>The last event taken from the job's stream, after which a new stream goes on.</summary>
    public string? LastEventId { get; init; }

    /// <summary>When the agent last printed a line, to the minute.</summary>
    public DateTimeOffset? LastOutputAt { get; init; }

    public DateTimeOffset? HandledAt { get; init; }

    public bool Ended => State is RequestState.Succeeded or RequestState.Failed or RequestState.Cancelled or RequestState.Refused;
}
