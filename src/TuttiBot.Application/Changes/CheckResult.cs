using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Changes;

/// <summary>What changed since the marker the check was given, and the marker to compare with next time.</summary>
public sealed record CheckResult(IReadOnlyList<DetectedChange> Changes, string Marker);
