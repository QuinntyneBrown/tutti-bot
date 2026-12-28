using System.Text.Json;
using TuttiBot.Application.Actions;

namespace TuttiBot.Application.Watch;

public sealed class WatchUpdateKind(IWatchStore items) : IActionKind
{
    public const string Name = "watchlist.update";

    public string Kind => Name;

    public string Use =>
        "{\"watchItemId\":\"…\",\"description\":\"…\"," + WatchFieldRules.Fields + "} changes one of your watched items. Give only the fields to change.";

    public string? Refuse(JsonElement values) =>
        FieldRule.Refuse(values, [new("watchItemId", FieldRule.IsId), .. WatchFieldRules.All(adds: false)])
        ?? (values.EnumerateObject().Count() == 1 ? "Nothing to change" : null);

    public string? Refuse(JsonElement values, Guid botId) => Refuse(values)
        ?? (items.Find(botId, values.GetProperty("watchItemId").GetGuid()) is null ? "The bot has no such watched item" : null);
}
