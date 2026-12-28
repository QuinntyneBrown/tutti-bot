namespace TuttiBot.Domain.Actions;

/// <summary>Everything about an action that an approval covers. <see cref="Values"/> is a JSON object.</summary>
public sealed record ActionContent(string Kind, Guid BotId, string Values, IReadOnlyList<ActionFile> Files);
