using System.Text.Json;
using TuttiBot.Application.Actions;

namespace TuttiBot.Application.Records;

public sealed class RecordsQueryKind(RecordQueryCatalog catalog) : IActionKind
{
    public const string Name = "records.query";

    public string Kind => Name;

    public string Use =>
        "{\"query\":\"…\",\"arguments\":{…}} looks something up in the records all bots share. Set more to true to read the result in "
        + $"your next step. The queries and their arguments are {catalog.Uses}.";

    public string? Refuse(JsonElement values) =>
        FieldRule.Refuse(values, FieldRule.Text("query", 100), new FieldRule("arguments", value => value.ValueKind == JsonValueKind.Object))
        ?? catalog.Refuse(values.GetProperty("query").GetString()!, values.GetProperty("arguments"));
}
