using System.Text.Json;
using TuttiBot.Application.Actions;

namespace TuttiBot.Application.Watch;

public sealed class WatchAddKind : IActionKind
{
    public const string Name = "watchlist.add";

    public string Kind => Name;

    public string Use => "{\"description\":\"…\"," + WatchFieldRules.Fields + "} watches something: you are woken each time it is due for a check.";

    public string? Refuse(JsonElement values) => FieldRule.Refuse(values, WatchFieldRules.All(adds: true));
}
