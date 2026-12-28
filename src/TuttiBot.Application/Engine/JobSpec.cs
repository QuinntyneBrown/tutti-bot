using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

/// <summary>What a feature asks of a job; <see cref="JobFactory"/> turns it into the exact draft.</summary>
public sealed record JobSpec(Guid BotId, RequestPurpose Purpose, string Prompt)
{
    /// <summary>The JSON schema of the output, or null for text.</summary>
    public string? Schema { get; init; }

    /// <summary>Raised by a message of the owner, who is waiting.</summary>
    public bool Urgent { get; init; }

    /// <summary>False is honoured only for research that follows no local job.</summary>
    public bool LocalOnly { get; init; } = true;

    /// <summary>Brought into Tutti's 60 to 14,400 seconds. Null takes the default of the purpose.</summary>
    public int? TimeLimitSeconds { get; init; }

    /// <summary>The requests this one comes after, as last saved.</summary>
    public IReadOnlyList<EngineRequest> After { get; init; } = [];

    /// <summary>Whether the prompt ends with the results of <see cref="After"/>, as data.</summary>
    public bool ReadsResults { get; init; }

    public Guid? WakeUpId { get; init; }

    public int? Step { get; init; }

    public int Attempt { get; init; } = 1;

    public int Rebuild { get; init; }

    public Guid? ActionId { get; init; }

    public Guid? ConversationId { get; init; }

    public Guid? BatchId { get; init; }

    public Guid? RetryOf { get; init; }
}
