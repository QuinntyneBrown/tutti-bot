namespace TuttiBot.Domain.Actions;

/// <summary>Everything about an action that an approval covers. <see cref="Values"/> is a JSON object.</summary>
/// <param name="Current">What the action would change, as JSON of how it was when shown; null when it changes nothing kept.</param>
public sealed record ActionContent(string Kind, Guid BotId, string Values, IReadOnlyList<ActionFile> Files, string? Current = null);
