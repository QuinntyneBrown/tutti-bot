using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

/// <summary>Whether actions of one kind run or ask.</summary>
/// <param name="Outside">It reaches somebody else and cannot be taken back.</param>
/// <param name="Default">What applies to every bot.</param>
/// <param name="Own">What applies to the one bot asked about instead, if anything does.</param>
public sealed record PolicyRule(string Kind, string Title, bool Outside, PolicyDecision Default, PolicyDecision? Own);
