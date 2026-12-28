using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Changes;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Watch;

/// <summary>Changes the named fields of a watched item, once.</summary>
public sealed class WatchUpdateHandler(IActionStore actions, IWatchStore items, ChangeFeed changes, TimeProvider clock) : IActionHandler
{
    public string Kind => WatchUpdateKind.Name;

    // The item and the end of the action are saved together, so a Running one has changed nothing.
    public bool SafeToRepeat => true;

    public void Execute(BotAction action)
    {
        using var values = JsonDocument.Parse(action.Values);
        var now = clock.GetUtcNow();
        if (items.Find(action.BotId, values.RootElement.GetProperty("watchItemId").GetGuid()) is { } item
            && items.TryUpdate(
                WatchFieldRules.Apply(item, values.RootElement, now) with { Untrusted = item.Untrusted || action.Tainted }, action.Id, now))
        {
            changes.Publish("bots", action.BotId);
        }
        else
        {
            actions.TryTransition(action.Id, ActionState.Running, ActionState.Failed);
        }
    }
}
