using TuttiBot.Application.Bots;

namespace TuttiBot.Application.Memory;

/// <summary>Finds near memories among those of one bot only (L2-020).</summary>
public interface IMemoryVectorIndex
{
    /// <summary>At most <paramref name="count"/> memories that score at least <paramref name="floor"/>, best first.</summary>
    /// <param name="model">Vectors of another model mean nothing beside this one and are left out.</param>
    IReadOnlyList<MemoryMatch> Nearest(BotScope scope, float[] vector, string model, int count, double floor);
}
