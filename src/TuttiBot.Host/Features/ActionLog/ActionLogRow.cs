using TuttiBot.Application.Actions;

namespace TuttiBot.Host.Features.ActionLog;

/// <summary>An entry as the list shows it.</summary>
/// <param name="Bot">Null when the bot was deleted.</param>
/// <param name="Kind">Null when it is no kind of action that there is.</param>
/// <param name="Title">What the action was, in words; null when its content was redacted.</param>
public sealed record ActionLogRow(
    long Id, string? Bot, string? Kind, string? Title, string? Policy, string Outcome, DateTimeOffset EndedAt)
{
    public static ActionLogRow Of(ActionLogEntry entry, ActionKindRegistry kinds)
    {
        var known = kinds.Find(entry.Kind) is not null;
        return new(
            entry.Id, entry.Bot, known ? entry.Kind : null,
            entry.Content is null ? null : known ? ActionTitle.Of(entry.Kind, entry.Content) : $"“{entry.Kind}” isn’t a known kind",
            entry.Policy, entry.Outcome, entry.EndedAt);
    }
}
