using System.Text.Json;
using TuttiBot.Application.Actions;

namespace TuttiBot.Application.Records;

public sealed class RecordsWriteKind(IRecordStore records) : IActionKind
{
    public const string Name = "records.write";

    public string Kind => Name;

    public string Use =>
        """
        {"type":"contact","name":"…","notes":"…"} or {"type":"entity","name":"…","kind":"…"} or {"type":"event","date":"YYYY-MM-DD","title":"…","notes":"…","yearly":true|false,"contactIds":["…"]}, each with "followUpOn":"YYYY-MM-DD"|null and "source":"https://…", adds to the records all bots share. An entity is a company or other thing and its kind says what it is. With "id" it changes the fields you give of that record. Look first whether it is there. Give source only for what a web page says.
        """.Trim();

    public string? Refuse(JsonElement values) => RecordFields.TypeOf(values) is { } type
        ? FieldRule.Refuse(values, RecordFields.Rules(type, adds: !values.TryGetProperty("id", out _)))
        : "Missing or invalid value: type";

    public string? Refuse(JsonElement values, Guid botId)
    {
        if (Refuse(values) is { } refused)
        {
            return refused;
        }

        if (values.TryGetProperty("id", out var id) && records.Find(RecordFields.TypeOf(values)!.Value, id.GetGuid()) is null)
        {
            return "There is no such record";
        }

        var contacts = RecordFields.ContactIds(values);
        return records.ContactNames(contacts).Count < contacts.Count ? "There is no such contact" : null;
    }
}
