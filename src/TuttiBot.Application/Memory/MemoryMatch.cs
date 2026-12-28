namespace TuttiBot.Application.Memory;

/// <param name="Score">1 for the same meaning, about 0 for none in common.</param>
public sealed record MemoryMatch(Guid Id, string Text, double Score, bool Untrusted = false);
