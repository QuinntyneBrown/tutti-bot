using System.Text.Json;
using TuttiBot.Application.Actions;

namespace TuttiBot.Application.Research;

public sealed class ResearchRunKind : IActionKind
{
    public const string Name = "research.run";

    public string Kind => Name;

    public string Use => """{"question":"…","watchItemIds":[]} looks something up on the web. The question must stand on its own.""";

    public string? Refuse(JsonElement values) => FieldRule.Refuse(
        values,
        FieldRule.Text("question", 2000),
        new FieldRule(
            "watchItemIds",
            ids => ids.ValueKind == JsonValueKind.Array && ids.GetArrayLength() <= 20 && ids.EnumerateArray().All(FieldRule.IsId),
            Required: false));

    public static Guid[] WatchItemIds(JsonElement values) => values.TryGetProperty("watchItemIds", out var given)
        ? [.. given.EnumerateArray().Select(id => id.GetGuid()).Distinct()]
        : [];
}
