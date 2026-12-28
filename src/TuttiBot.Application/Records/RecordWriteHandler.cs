using System.Globalization;
using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Bots;
using TuttiBot.Application.Changes;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Records;

namespace TuttiBot.Application.Records;

/// <summary>Adds a shared record or changes the named fields of one, once.</summary>
public sealed class RecordWriteHandler(
    IActionStore actions, IRecordStore records, RecordSource source, DefaultBot defaultBot, ChangeFeed changes, TimeProvider clock)
    : IActionHandler
{
    public string Kind => RecordsWriteKind.Name;

    // The record and the end of the action are saved together, so a Running one has written nothing.
    public bool SafeToRepeat => true;

    public void Execute(BotAction action)
    {
        using var held = JsonDocument.Parse(action.Values);
        var values = held.RootElement;
        var now = clock.GetUtcNow();
        var old = values.TryGetProperty("id", out var id) ? records.FindContact(id.GetGuid()) : null;
        if (id.ValueKind != JsonValueKind.Undefined && old is null)
        {
            actions.TryTransition(action.Id, ActionState.Running, ActionState.Failed);
            return;
        }

        var record = new Contact(
            old?.Id ?? action.Id,
            values.TryGetProperty("name", out var name) ? name.GetString()!.Trim() : old!.Name,
            values.TryGetProperty("notes", out var notes) ? notes.GetString()!.Trim() : old?.Notes ?? "",
            values.TryGetProperty("followUpOn", out var on) ? FollowUp(on, old) : old?.FollowUp,
            action.BotId,
            source.Of(action, values.TryGetProperty("source", out var claimed) ? claimed.GetString() : null),
            now,
            old?.Untrusted == true || action.Tainted);
        if (records.TrySave(record, action.Id, now))
        {
            changes.Publish("records");
        }
    }

    // The bots the owner chose stay; otherwise it is the default bot, since a bot does not choose who is woken.
    private FollowUp? FollowUp(JsonElement on, SharedRecord? old) => on.GetString() is { } day
        ? new(
            DateOnly.ParseExact(day, "yyyy-MM-dd", CultureInfo.InvariantCulture),
            old?.FollowUp?.BotIds ?? [defaultBot.Find()!.Id])
        : null;
}
