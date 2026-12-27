using TuttiBot.Application.Think;

namespace TuttiBot.Application.Tests;

public sealed class AnswerValidatorTests
{
    private readonly AnswerValidator validator = new();

    // Traces to: L2-010
    [Fact]
    public void A_fitting_answer_is_read()
    {
        var answer = validator.Parse("""{"actions":[{"kind":"message.owner","values":{"text":"Hi"},"reason":"asked"}],"more":false}""");

        Assert.Equal("message.owner", Assert.Single(answer!.Actions).Kind);
        Assert.False(answer.More);
    }

    // Traces to: L2-010
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("[]")]
    [InlineData("\"text\"")]
    [InlineData("""{"actions":[]}""")]
    [InlineData("""{"actions":[],"more":false,"extra":1}""")]
    [InlineData("""{"actions":[{"kind":"a","values":1,"reason":"r"}],"more":false}""")]
    [InlineData("""{"actions":[{"kind":"\ud800","values":{},"reason":"r"}],"more":false}""")] // Traces to: L2-033
    [InlineData("""{"actions":[{"kind":"a","values":{},"reason":"\ud800"}],"more":false}""")]
    public void Anything_else_is_refused(string? output) => Assert.Null(validator.Parse(output));
}
