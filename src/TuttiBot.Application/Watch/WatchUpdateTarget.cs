using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Watch;

/// <summary>The item as it is now, so that a request over an older version is shown again instead of run.</summary>
public sealed class WatchUpdateTarget(IWatchStore items) : IActionTarget
{
    public string Kind => WatchUpdateKind.Name;

    public object? Current(BotAction action)
    {
        using var values = JsonDocument.Parse(action.Values);
        return items.Find(action.BotId, values.RootElement.GetProperty("watchItemId").GetGuid()) is { } item
            ? new
            {
                description = item.Description, url = item.Url, interval = $"{item.Interval}".ToLowerInvariant(), targetPrice = item.Target?.ToString(),
            }
            : null;
    }
}
