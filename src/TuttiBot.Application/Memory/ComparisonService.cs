using TuttiBot.Application.Bots;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Think;
using TuttiBot.Domain.Engine;
using TuttiBot.Domain.Memories;

namespace TuttiBot.Application.Memory;

/// <summary>Adds what is new at once and has a job decide on what is near to a memory (L2-017).</summary>
public sealed class ComparisonService(
    IMemoryStore memories,
    IMemoryVectorIndex index,
    IEmbeddingModel model,
    SimilarityFloor floor,
    CallBudget calls,
    JobFactory jobs,
    RequestSignals signals,
    ChangeFeed changes,
    TimeProvider clock)
{
    private const int MostNear = 5;

    public void StartDue()
    {
        if (!model.Available)
        {
            return;
        }

        foreach (var batch in memories.ToCompare(clock.GetUtcNow()))
        {
            Start(batch);
        }
    }

    private void Start(ExtractionBatch batch)
    {
        var scope = new BotScope(batch.BotId);
        var near = memories.Items(batch.Id)
            .ConvertAll(item => (Item: item, Near: index.Nearest(scope, model.Embed(item.Text), model.Name, MostNear, floor.Value)));
        memories.Add(batch, near.Where(pair => pair.Near.Count == 0).Select(pair => (pair.Item, New(batch, pair.Item))).ToList());
        changes.Publish("memories", batch.BotId);
        near.RemoveAll(pair => pair.Near.Count == 0);

        // Those that no longer fit one prompt are compared by the next job.
        while (near.Count > 1 && ComparisonPrompt.Write(near).Length > ContextBuilder.Budget)
        {
            near.RemoveAt(near.Count - 1);
        }

        if (near.Count > 0 && calls.TryReserve(batch.BotId))
        {
            memories.Offer(
                [.. near.Select(pair => pair.Item with { Offered = [.. pair.Near.Select(memory => memory.Id)] })],
                jobs.Draft(new JobSpec(batch.BotId, RequestPurpose.Compare, ComparisonPrompt.Write(near))
                {
                    Schema = ComparisonSchema.Json,
                    ConversationId = batch.ConversationId,
                    BatchId = batch.Id,
                }));
            signals.SendNow();
            changes.Publish("work", batch.BotId);
        }
    }

    private Domain.Memories.Memory New(ExtractionBatch batch, ComparedItem item)
    {
        var now = clock.GetUtcNow();
        return new(Guid.NewGuid(), batch.BotId, item.Type, item.Text, item.Sources, now, now)
        {
            Vector = model.Embed(item.Text),
            Model = model.Name,
        };
    }
}
