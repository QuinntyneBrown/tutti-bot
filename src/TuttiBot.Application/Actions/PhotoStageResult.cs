namespace TuttiBot.Application.Actions;

public sealed record PhotoStageResult(
    string StagingDirectory,
    IReadOnlyDictionary<string, string> OriginalHashes,
    IReadOnlyList<string> StagedFiles);
