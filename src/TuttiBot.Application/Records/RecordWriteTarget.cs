using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Records;

/// <summary>The record as it is now, so that a request over an older version is shown again instead of run.</summary>
public sealed class RecordWriteTarget(IRecordStore records) : IActionTarget
{
    public string Kind => RecordsWriteKind.Name;

    public object? Current(BotAction action)
    {
        using var values = JsonDocument.Parse(action.Values);
        return values.RootElement.TryGetProperty("id", out var id) && records.FindContact(id.GetGuid()) is { } contact
            ? new { name = contact.Name, notes = contact.Notes, followUpOn = contact.FollowUp?.On }
            : null;
    }
}
