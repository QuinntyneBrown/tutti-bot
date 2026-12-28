using TuttiBot.Application.Changes;

namespace TuttiBot.Application.Watch;

/// <summary>What the owner does to a bot's watchlist.</summary>
public sealed class WatchService(IWatchStore items, ChangeFeed changes)
{
    /// <summary>The owner has read the item and takes it as their own.</summary>
    public bool Confirm(Guid botId, Guid itemId)
    {
        var confirmed = items.Confirm(botId, itemId);
        if (confirmed)
        {
            changes.Publish("bots", botId);
        }

        return confirmed;
    }
}
