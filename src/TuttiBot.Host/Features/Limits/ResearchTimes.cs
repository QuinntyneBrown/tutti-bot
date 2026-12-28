namespace TuttiBot.Host.Features.Limits;

/// <summary>The local times, as "08:00", at which a bot looks for news every day.</summary>
public sealed record ResearchTimes(IReadOnlyList<string>? Times);
