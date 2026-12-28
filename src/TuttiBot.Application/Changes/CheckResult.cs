using TuttiBot.Domain.Chat;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Changes;

/// <summary>What changed since the marker the check was given, and the marker to compare with next time.</summary>
public sealed record CheckResult(IReadOnlyList<DetectedChange> Changes, string Marker)
{
    /// <summary>When watched items are checked next, saved with the marker.</summary>
    public IReadOnlyDictionary<Guid, DateTimeOffset> NextChecks { get; init; } = new Dictionary<Guid, DateTimeOffset>();

    /// <summary>The requests whose jobs are reported as stalled now.</summary>
    public IReadOnlyList<Guid> StalledJobs { get; init; } = [];

    /// <summary>What the host tells the owner itself, without a wake-up.</summary>
    public IReadOnlyList<Message> Notices { get; init; } = [];

    /// <summary>The files that are new no more.</summary>
    public IReadOnlyList<FoundFile> SeenFiles { get; init; } = [];
}
