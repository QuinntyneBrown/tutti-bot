using TuttiBot.Application.Changes;

namespace TuttiBot.Application.Memory;

/// <summary>Indexes pending memories once when the local embedding model becomes available (L2-064).</summary>
public sealed class DeferredIndexer(IMemoryStore memories, IEmbeddingModel model, ChangeFeed changes)
{
    public int PendingCount() => memories.PendingIndexingCount();

    public int IndexPending(int limit = 100)
    {
        if (!model.Available)
        {
            return 0;
        }

        var indexed = 0;
        foreach (var item in memories.Unindexed(limit))
        {
            if (!model.Available)
            {
                break;
            }

            memories.SetVector(item.Id, item.BotId, model.Embed(item.Text), model.Name);
            indexed++;
        }

        if (indexed > 0)
        {
            changes.Publish("memories");
            changes.Publish("health");
        }

        return indexed;
    }
}
