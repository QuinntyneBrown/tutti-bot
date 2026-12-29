using TuttiBot.Domain.Wake;

namespace TuttiBot.Host.Features.Jobs;

/// <summary>One job in full, with its row as <see cref="Job"/>.</summary>
/// <param name="TuttiId">Tutti's ID of the job, or null while Tutti does not have it.</param>
/// <param name="Origin">What woke the bot that started it, or null for a job that keeps memories.</param>
/// <param name="Retried">It asked for the same again after an answer that could not be used.</param>
/// <param name="Output">What the agent gave back. It is outside text.</param>
public sealed record JobView(
    JobRow Job,
    Guid? TuttiId,
    WakeOrigin? Origin,
    DateTimeOffset? WokenAt,
    int? TimeLimitSeconds,
    bool LocalOnly,
    bool Retried,
    string? Output,
    bool NeedsDecision = false);
