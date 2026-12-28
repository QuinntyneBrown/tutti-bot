namespace TuttiBot.Application.Actions;

/// <summary>Which entries to show. A null lets all through.</summary>
public sealed record ActionLogFilter(Guid? BotId = null, string? Kind = null, string? Outcome = null);
