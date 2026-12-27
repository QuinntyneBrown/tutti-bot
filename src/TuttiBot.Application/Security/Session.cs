namespace TuttiBot.Application.Security;

/// <summary>A signed-in browser. Only the hashes of its ID and token are saved.</summary>
public sealed record Session(string IdHash, string TokenHash, DateTimeOffset LastUsedAt);
