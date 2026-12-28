using System.Globalization;
using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Domain.Records;

namespace TuttiBot.Application.Records;

/// <summary>The fields that a bot may write of each type of record. A field it does not name stays as it is.</summary>
public static class RecordFields
{
    public const string Types = "contact|entity|event";

    /// <summary>The type that the values name, or null.</summary>
    public static RecordType? TypeOf(JsonElement values) =>
        values.ValueKind == JsonValueKind.Object && values.TryGetProperty("type", out var type) && type.ValueKind == JsonValueKind.String
        && Types.Split('|').Contains(type.GetString())
            ? Enum.Parse<RecordType>(type.GetString()!, ignoreCase: true)
            : null;

    public static FieldRule[] Rules(RecordType type, bool adds) =>
    [
        new("type", _ => true),
        new("id", FieldRule.IsId, false),
        new("followUpOn", value => value.ValueKind == JsonValueKind.Null || FieldRule.IsDay(value), false),
        FieldRule.Text("source", RecordSource.Length, required: false),
        .. type switch
        {
            RecordType.Contact => (FieldRule[])
            [
                FieldRule.Text("name", Contact.NameLength, adds), Optional("notes", Contact.NotesLength),
            ],
            RecordType.Entity => [FieldRule.Text("name", Entity.NameLength, adds), FieldRule.Text("kind", Entity.KindLength, adds)],
            _ =>
            [
                new("date", FieldRule.IsDay, adds), FieldRule.Text("title", LifeEvent.TitleLength, adds),
                Optional("notes", LifeEvent.NotesLength),
                new("yearly", value => value.ValueKind is JsonValueKind.True or JsonValueKind.False, false),
                new("contactIds", IsContacts, false),
            ],
        },
    ];

    /// <summary>The record with the fields that <paramref name="values"/> names, which must fit the rules.</summary>
    /// <param name="old">The record to change, or null to make one.</param>
    /// <param name="made">What the host itself writes of the record.</param>
    public static SharedRecord Apply(RecordType type, SharedRecord? old, JsonElement values, WrittenRecord made)
    {
        var (id, followUp, writer, source, at, untrusted) = made;
        string Text(string name, string? before) => values.TryGetProperty(name, out var value) ? value.GetString()!.Trim() : before ?? "";
        return type switch
        {
            RecordType.Contact => new Contact(
                id, Text("name", (old as Contact)?.Name), Text("notes", (old as Contact)?.Notes), followUp, writer, source, at, untrusted),
            RecordType.Entity => new Entity(
                id, Text("name", (old as Entity)?.Name), Text("kind", (old as Entity)?.Kind), followUp, writer, source, at, untrusted),
            _ => new LifeEvent(
                id, values.TryGetProperty("date", out var date) ? Day(date)!.Value : ((LifeEvent)old!).Date,
                Text("title", (old as LifeEvent)?.Title), Text("notes", (old as LifeEvent)?.Notes),
                values.TryGetProperty("yearly", out var yearly) ? yearly.GetBoolean() : old is LifeEvent { Yearly: true },
                values.TryGetProperty("contactIds", out _) ? ContactIds(values) : (old as LifeEvent)?.ContactIds ?? [],
                followUp, writer, source, at, untrusted),
        };
    }

    public static IReadOnlyList<Guid> ContactIds(JsonElement values) =>
        values.TryGetProperty("contactIds", out var ids) ? [.. ids.EnumerateArray().Select(id => id.GetGuid()).Distinct()] : [];

    /// <summary>Null for a null.</summary>
    public static DateOnly? Day(JsonElement value) => value.GetString() is { } day
        ? DateOnly.ParseExact(day, "yyyy-MM-dd", CultureInfo.InvariantCulture)
        : null;

    private static FieldRule Optional(string name, int max) =>
        new(name, value => value.ValueKind == JsonValueKind.String && value.GetString()!.Length <= max, false);

    private static bool IsContacts(JsonElement value) => value.ValueKind == JsonValueKind.Array
        && value.GetArrayLength() <= LifeEvent.MostContacts && value.EnumerateArray().All(FieldRule.IsId);
}
