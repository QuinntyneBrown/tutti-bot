using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Changes;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Records;

/// <summary>Deletes one shared record.</summary>
public sealed class RecordDeleteHandler(IActionStore actions, IRecordStore records, ChangeFeed changes, TimeProvider clock) : IActionHandler
{
    public string Kind => RecordsDeleteKind.Name;

    // The record goes with the end of the action, so a Running one has deleted nothing.
    public bool SafeToRepeat => true;

    public void Execute(BotAction action)
    {
        using var values = JsonDocument.Parse(action.Values);
        if (records.TryDelete(RecordFields.TypeOf(values.RootElement)!.Value, values.RootElement.GetProperty("id").GetGuid(), action.Id, clock.GetUtcNow()))
        {
            changes.Publish("records");
        }
        else
        {
            actions.TryTransition(action.Id, ActionState.Running, ActionState.Failed);
        }
    }
}
