namespace TuttiBot.Domain.Bots;

/// <summary>A local clock time at which a bot looks for news every day, and when the owner set it.</summary>
public sealed record ResearchTime(TimeOnly At, DateTimeOffset AddedAt);
