using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Domain.Records;

namespace TuttiBot.Application.Records;

/// <summary>The only way a bot reads shared records: named questions whose arguments are values, never SQL (L2-024).</summary>
public sealed class RecordQueryCatalog(IRecordStore records, RecordText text, TimeProvider clock)
{
    private const int TextLength = 200;

    private static readonly FieldRule Text =
        new("text", value => value.ValueKind == JsonValueKind.String && value.GetString()!.Length <= TextLength);

    private readonly RecordQuery[] queries =
    [
        new(
            "contacts.search",
            "{\"text\":\"…\"}: contacts whose name or notes hold the text, or all for \"\"",
            [Text],
            arguments => text.Rows(records.SearchContacts(arguments.GetProperty("text").GetString()!))),
        new(
            "contacts.named",
            "{\"text\":\"…\"}: contacts that a longer text names",
            [new("text", value => value.ValueKind == JsonValueKind.String)],
            arguments => Named(records, text, arguments.GetProperty("text").GetString()!)),
        new(
            "followups.due",
            "{\"days\":1 to 366}: records whose follow-up or date falls in the next days",
            [new("days", value => value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var days) && days is >= 1 and <= 366)],
            arguments => Due(records, text, clock, arguments.GetProperty("days").GetInt32())),
        new(
            "contacts.events",
            "{\"contactId\":\"…\"}: that contact's life events",
            [new("contactId", FieldRule.IsId)],
            arguments => text.Rows(records.EventsOf(arguments.GetProperty("contactId").GetGuid()))),
        new(
            "entities.search",
            "{\"text\":\"…\"}: entities whose name or kind holds the text",
            [Text],
            arguments => text.Rows(records.SearchEntities(arguments.GetProperty("text").GetString()!))),
        new(
            "events.between",
            "{\"from\":\"YYYY-MM-DD\",\"to\":\"YYYY-MM-DD\"}: life events dated in the range",
            [new("from", FieldRule.IsDay), new("to", FieldRule.IsDay)],
            arguments => text.Rows(records.EventsBetween(
                RecordFields.Day(arguments.GetProperty("from"))!.Value, RecordFields.Day(arguments.GetProperty("to"))!.Value))),
    ];

    public string Uses => string.Join("; ", queries.Select(query => $"{query.Name} {query.Use}"));

    /// <summary>Why nothing can be run for the name and arguments, or null when it can.</summary>
    public string? Refuse(string name, JsonElement arguments) =>
        Find(name) is { } query ? FieldRule.Refuse(arguments, query.Arguments) : "There is no such query";

    /// <summary>Runs a query that is not refused.</summary>
    public Found<QueryRow> Run(string name, JsonElement arguments) => Find(name)!.Run(arguments);

    private static Found<QueryRow> Named(IRecordStore records, RecordText text, string said) => text.Rows(new Found<SharedRecord>(
        [.. NamedContacts.In(said, records.ContactNames()).Select(id => records.Find(RecordType.Contact, id)).OfType<SharedRecord>()], 0));

    private static Found<QueryRow> Due(IRecordStore records, RecordText text, TimeProvider clock, int days)
    {
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
        var due = records.Upcoming(today, today.AddDays(days))
            .Select(record => (Record: record, On: record.DueIn(today, today.AddDays(days)))).Where(record => record.On is not null)
            .OrderBy(record => record.On).ToList();
        var shown = due.Take(Found<QueryRow>.Most).ToList();
        var rows = text.Rows(new Found<SharedRecord>([.. shown.Select(record => record.Record)], due.Count - shown.Count));
        return rows with { Rows = [.. rows.Rows.Zip(shown, (row, record) => row with { Text = $"{record.On:yyyy-MM-dd} {row.Text}" })] };
    }

    private RecordQuery? Find(string name) => Array.Find(queries, query => query.Name == name);
}
