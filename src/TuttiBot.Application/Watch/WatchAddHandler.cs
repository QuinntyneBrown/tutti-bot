using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Chat;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Watch;

namespace TuttiBot.Application.Watch;

/// <summary>Adds an item to the bot's watchlist, once.</summary>
public sealed class WatchAddHandler(
    IActionStore actions, IWatchStore items, HostVoice voice, ChangeFeed changes, TimeProvider clock) : IActionHandler
{
    public string Kind => WatchAddKind.Name;

    // The item and the end of the action are saved together, so a Running one has added nothing.
    public bool SafeToRepeat => true;

    public void Execute(BotAction action)
    {
        using var values = JsonDocument.Parse(action.Values);
        var now = clock.GetUtcNow();
        var item = WatchFieldRules.Apply(
            new(Guid.NewGuid(), action.BotId, "", null, WatchInterval.Daily, now, null, action.Tainted), values.RootElement, now);
        if (items.TryAdd(item, action.Id, now))
        {
            changes.Publish("bots", action.BotId);
        }
        else if (actions.TryTransition(action.Id, ActionState.Running, ActionState.Failed))
        {
            voice.Say(action.BotId, $"Nothing was added to the watchlist. It already holds {WatchItem.MostPerBot} items.");
        }
    }
}
