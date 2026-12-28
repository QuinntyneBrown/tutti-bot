namespace TuttiBot.Application.Actions;

public sealed class ActionKindRegistry(IEnumerable<IActionKind> kinds)
{
    private readonly Dictionary<string, IActionKind> byName = kinds.ToDictionary(kind => kind.Kind, StringComparer.Ordinal);

    public IReadOnlyCollection<string> Names => byName.Keys;

    public IActionKind? Find(string kind) => byName.GetValueOrDefault(kind);
}
