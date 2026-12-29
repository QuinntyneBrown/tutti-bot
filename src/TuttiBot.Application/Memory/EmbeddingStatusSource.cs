using TuttiBot.Application.Status;

namespace TuttiBot.Application.Memory;

/// <summary>Reports delayed memory indexing and incomplete recall while the embedding model is unavailable (L2-018, L2-019, L2-064).</summary>
public sealed class EmbeddingStatusSource(IEmbeddingModel model, IMemoryStore memories) : IStatusSource
{
    public IEnumerable<SystemCondition> Read()
    {
        if (model.Available)
        {
            yield break;
        }

        var pending = memories.PendingIndexingCount();
        var countText = pending == 1 ? "1 item waiting" : $"{pending} items waiting";
        var reason = string.IsNullOrWhiteSpace(model.Problem) ? "" : $" ({model.Problem})";
        yield return new(
            "embedding",
            ConditionTone.Warning,
            $"Memory indexing is delayed and recall is incomplete{reason}. {countText} to be indexed.",
            "Open health",
            "/health");
    }
}
