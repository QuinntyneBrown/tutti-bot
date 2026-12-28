using System.Text.Json;
using TuttiBot.Application.Actions;

namespace TuttiBot.Host.Features.ActionLog;

/// <summary>Everything the log keeps of one action.</summary>
/// <param name="Values">Null when the bot was deleted, and then <paramref name="Reason"/> is too.</param>
/// <param name="Decision">Approved, Declined or Expired; null when the owner was not asked.</param>
/// <param name="Detail">Why it was rejected, or how an outside action ended.</param>
public sealed record ActionEntryView(
    ActionLogRow Row,
    string? Reason,
    JsonElement? Values,
    string? Decision,
    string? Channel,
    DateTimeOffset? DecidedAt,
    string? Detail,
    DateTimeOffset? ProposedAt)
{
    public static ActionEntryView Of(ActionLogEntry entry, ActionKindRegistry kinds) => new(
        ActionLogRow.Of(entry, kinds), entry.Reason,
        entry.Content is null ? null : JsonSerializer.Deserialize<JsonElement>(entry.Content),
        entry.Decision, entry.Channel, entry.DecidedAt, entry.Detail, entry.ProposedAt);
}
