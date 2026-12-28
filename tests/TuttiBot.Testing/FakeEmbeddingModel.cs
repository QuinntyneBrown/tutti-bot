using System.Security.Cryptography;
using System.Text;
using TuttiBot.Application.Memory;

namespace TuttiBot.Testing;

/// <summary>Hashed words in 384 dimensions, of length one: the same text always gives the same vector.</summary>
public sealed class FakeEmbeddingModel : IEmbeddingModel
{
    public string Name => "fake-hashed-words";

    public bool Available { get; set; } = true;

    public string? Problem => Available ? null : "The fake embedding model is switched off.";

    public bool TryLoad() => Available;

    public float[] Embed(string text)
    {
        if (!Available)
        {
            throw new InvalidOperationException(Problem);
        }

        var vector = new float[IEmbeddingModel.Dimensions];
        foreach (var word in text.ToLowerInvariant().Split([' ', '\n', '\t', '.', ',', '?', '!'], StringSplitOptions.RemoveEmptyEntries))
        {
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(word));
            vector[BitConverter.ToUInt16(hash) % vector.Length] += 1;
        }

        var length = MathF.Sqrt(vector.Sum(value => value * value));
        if (length == 0)
        {
            vector[0] = 1;
            return vector;
        }

        return vector.Select(value => value / length).ToArray();
    }
}
