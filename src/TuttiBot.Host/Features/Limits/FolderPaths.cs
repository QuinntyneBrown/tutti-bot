namespace TuttiBot.Host.Features.Limits;

/// <summary>The folders in which a new file wakes a bot.</summary>
public sealed record FolderPaths(IReadOnlyList<string>? Paths);
