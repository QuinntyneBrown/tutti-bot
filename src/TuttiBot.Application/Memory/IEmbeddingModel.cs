namespace TuttiBot.Application.Memory;

/// <summary>The local model that turns a text into a vector of length one (ADR 0020).</summary>
public interface IEmbeddingModel
{
    const int Dimensions = 384;

    string Name { get; }

    bool Available { get; }

    /// <summary>In plain words why it is not available, or null.</summary>
    string? Problem { get; }

    /// <summary>Loads the model unless it is loaded. False when that is not possible now.</summary>
    bool TryLoad();

    float[] Embed(string text);
}
