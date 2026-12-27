using TuttiBot.Application.Memory;
using TuttiBot.Testing;

namespace TuttiBot.Infrastructure.Tests;

public sealed class FakeEmbeddingModelTests
{
    // Traces to: L2-071
    [Fact]
    public void The_same_text_gives_the_same_vector_of_length_one()
    {
        var model = new FakeEmbeddingModel();

        var vector = model.Embed("A synthetic peanut allergy.");

        Assert.Equal(IEmbeddingModel.Dimensions, vector.Length);
        Assert.Equal(vector, model.Embed("a synthetic PEANUT allergy"));
        Assert.Equal(1.0, vector.Sum(value => value * value), 3);
    }
}
