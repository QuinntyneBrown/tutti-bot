using TuttiBot.Domain.Watch;

namespace TuttiBot.Application.Watch;

/// <summary>Watched items and their prices, which are exact records and never memories (L2-026).</summary>
public interface IWatchStore
{
    /// <summary>The bot's items, the oldest first.</summary>
    IReadOnlyList<WatchItem> List(Guid botId);

    WatchItem? Find(Guid botId, Guid itemId);

    /// <summary>
    /// Adds the item and marks the action that wrote it, if one did, as done, in one transaction. False, saving
    /// nothing, when the bot has too many or the action no longer runs.
    /// </summary>
    bool TryAdd(WatchItem item, Guid? actionId, DateTimeOffset at);

    /// <summary>Saves the changed item and ends the action, as for <see cref="TryAdd"/>. False when the item is gone.</summary>
    bool TryUpdate(WatchItem item, Guid? actionId, DateTimeOffset at);

    /// <summary>The last readings of each of the bot's items, the newest first.</summary>
    IReadOnlyList<PriceReading> Readings(Guid botId, int perItem);

    /// <summary>Takes the outside mark off an item. False when the bot has no such item.</summary>
    bool Confirm(Guid botId, Guid itemId);

    /// <summary>Deletes the item and its readings. False when the bot has no such item.</summary>
    bool Delete(Guid botId, Guid itemId);
}
