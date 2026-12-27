namespace TuttiBot.Application.Memory;

/// <summary>The local model that turns a text into a vector of length one (ADR 0020).</summary>
public interface IEmbeddingModel
{
    const int Dimensions = 384;

    string Name { get; }

    bool Available { get; }

    float[] Embed(string text);
}
