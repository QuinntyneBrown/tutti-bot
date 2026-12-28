using System.Text.Json;
using TuttiBot.Application.Actions;

namespace TuttiBot.Application.Records;

public sealed class RecordsDeleteKind(IRecordStore records) : IActionKind
{
    public const string Name = "records.delete";

    public string Kind => Name;

    public string Use => "{\"type\":\"" + RecordFields.Types + "\",\"id\":\"…\"} deletes a shared record. Give its ID and never several at once.";

    public string? Refuse(JsonElement values) => RecordFields.TypeOf(values) is null
        ? "Missing or invalid value: type"
        : FieldRule.Refuse(values, new("type", _ => true), new FieldRule("id", FieldRule.IsId));

    public string? Refuse(JsonElement values, Guid botId) => Refuse(values)
        ?? (records.Find(RecordFields.TypeOf(values)!.Value, values.GetProperty("id").GetGuid()) is null ? "There is no such record" : null);
}
