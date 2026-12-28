using TuttiBot.Application.Bots;

namespace TuttiBot.Application.Memory;

/// <summary>Finds what one bot remembers about a text. The scope is the only way to say which bot (L2-020).</summary>
public sealed class RecallService(IMemoryVectorIndex index, IEmbeddingModel model, SimilarityFloor floor)
{
    public const int MostRecalled = 8;

    /// <summary>Best first, and none while the model is not available.</summary>
    public IReadOnlyList<MemoryMatch> Recall(BotScope scope, string about) => model.Available && !string.IsNullOrWhiteSpace(about)
        ? index.Nearest(scope, model.Embed(about), model.Name, MostRecalled, floor.Value)
        : [];
}
