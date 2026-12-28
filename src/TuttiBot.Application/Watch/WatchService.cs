using System.Globalization;
using TuttiBot.Application.Bots;
using TuttiBot.Application.Changes;
using TuttiBot.Domain;
using TuttiBot.Domain.Watch;

namespace TuttiBot.Application.Watch;

/// <summary>What the owner does to a bot's watchlist.</summary>
public sealed class WatchService(IWatchStore items, IBotStore bots, ChangeFeed changes, TimeProvider clock)
{
    /// <returns>Null when there is no such bot.</returns>
    /// <exception cref="DomainException">Names every field to fix.</exception>
    public WatchItem? Add(Guid botId, string? description, string? url, string? interval, string? targetPrice, string? currency)
    {
        if (bots.Find(botId) is not { } bot)
        {
            return null;
        }

        var now = clock.GetUtcNow();
        var often = Array.IndexOf(Enum.GetNames<WatchInterval>(), interval);
        var item = WatchItem.Create(botId, description, url, (WatchInterval)often, Target(targetPrice, currency), now);
        if (!items.TryAdd(item, null, now))
        {
            throw new DomainException(
                "description", $"{bot.Name} already watches {WatchItem.MostPerBot} items. Stop watching one before adding another.");
        }

        changes.Publish("bots", botId);
        return item;
    }

    /// <summary>The owner has read the item and takes it as their own.</summary>
    public bool Confirm(Guid botId, Guid itemId) => Changed(botId, items.Confirm(botId, itemId));

    /// <summary>Removes the item and its prices.</summary>
    public bool Stop(Guid botId, Guid itemId) => Changed(botId, items.Delete(botId, itemId));

    private bool Changed(Guid botId, bool changed)
    {
        if (changed)
        {
            changes.Publish("bots", botId);
        }

        return changed;
    }

    // A comma is refused, since some mean thousands by it and others pence. An amount of 0 is refused by the item.
    private static Price? Target(string? amount, string? currency) => string.IsNullOrWhiteSpace(amount)
        ? null
        : new(
            decimal.TryParse(amount.Trim(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var number) ? number : 0,
            currency ?? "");
}
