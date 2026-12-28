using System.Text.Json;
using TuttiBot.Application.Actions;

namespace TuttiBot.Application.Records;

/// <summary>The only way a bot reads shared records: named questions whose arguments are values, never SQL (L2-024).</summary>
public sealed class RecordQueryCatalog(IRecordStore records, RecordText text)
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

    private RecordQuery? Find(string name) => Array.Find(queries, query => query.Name == name);
}
