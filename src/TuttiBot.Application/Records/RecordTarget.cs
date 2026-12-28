using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Bots;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Records;

namespace TuttiBot.Application.Records;

/// <summary>The record as it is now, so that a request over an older version is shown again instead of run.</summary>
/// <param name="kind">The kind of action that names a record with its type and ID.</param>
public sealed class RecordTarget(string kind, IRecordStore records, IBotStore bots) : IActionTarget
{
    public string Kind => kind;

    public object? Current(BotAction action)
    {
        using var held = JsonDocument.Parse(action.Values);
        var values = held.RootElement;
        if (!values.TryGetProperty("id", out var id) || records.Find(RecordFields.TypeOf(values)!.Value, id.GetGuid()) is not { } record)
        {
            return null;
        }

        var fields = new Dictionary<string, object?>();
        switch (record)
        {
            case Contact contact:
                (fields["record"], fields["note"]) = ($"Contact: {contact.Name}", contact.Notes);
                break;
            case Entity entity:
                (fields["record"], fields["kind"]) = ($"Entity: {entity.Name}", entity.Kind);
                break;
            case LifeEvent happens:
                (fields["record"], fields["date"], fields["note"]) = ($"Life event: {happens.Title}", happens.Date, happens.Notes);
                fields["everyYear"] = happens.Yearly ? "Yes" : null;
                fields["contacts"] = string.Join(", ", records.ContactNames(happens.ContactIds).Values);
                break;
        }

        fields["followUp"] = record.FollowUp?.On;
        fields["writtenBy"] = record.WrittenBy is { } bot ? bots.Find(bot)?.Name ?? "A deleted bot" : "You";
        fields["writtenAt"] = record.WrittenAt;
        fields["source"] = record.Source;
        return fields;
    }
}
