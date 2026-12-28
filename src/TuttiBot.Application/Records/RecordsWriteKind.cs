using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Domain.Records;

namespace TuttiBot.Application.Records;

public sealed class RecordsWriteKind(IRecordStore records) : IActionKind
{
    public const string Name = "records.write";

    public string Kind => Name;

    public string Use =>
        """
        {"type":"contact","id":"…","name":"…","notes":"…","followUpOn":"YYYY-MM-DD"|null,"source":"https://…"} adds a contact to the records all bots share, or with an id changes the fields you give of that one. Look first whether it is there. Give source only for what a web page says.
        """;

    public string? Refuse(JsonElement values) => FieldRule.Refuse(
        values,
        new FieldRule("type", value => value.ValueKind == JsonValueKind.String && value.GetString() == "contact"),
        new FieldRule("id", FieldRule.IsId, false),
        FieldRule.Text("name", Contact.NameLength, required: !values.TryGetProperty("id", out _)),
        new FieldRule("notes", value => value.ValueKind == JsonValueKind.String && value.GetString()!.Length <= Contact.NotesLength, false),
        new FieldRule("followUpOn", value => value.ValueKind == JsonValueKind.Null || FieldRule.IsDay(value), false),
        FieldRule.Text("source", RecordSource.Length, required: false));

    public string? Refuse(JsonElement values, Guid botId) => Refuse(values)
        ?? (values.TryGetProperty("id", out var id) && records.FindContact(id.GetGuid()) is null ? "There is no such record" : null);
}
