namespace TuttiBot.Application.Actions;

public sealed record PhotoCheckResult(
    IReadOnlyList<string> ChangedOriginals,
    IReadOnlyList<string> NewFiles);
