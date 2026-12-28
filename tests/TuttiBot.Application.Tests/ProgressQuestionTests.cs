using TuttiBot.Application.Chat;

namespace TuttiBot.Application.Tests;

public sealed class ProgressQuestionTests
{
    // Traces to: L2-014
    [Theory]
    [InlineData("How's it going?", true)]
    [InlineData("How’s it going", true)]
    [InlineData("hows it going", true)]
    [InlineData("  HOW'S IT GOING?!\n", true)]
    [InlineData("How's it going with the insurance?", false)]
    [InlineData("How's it going 2?", false)]
    [InlineData("Going", false)]
    public void Only_the_question_in_any_spelling_matches(string text, bool matches) =>
        Assert.Equal(matches, ProgressQuestion.Matches(text));
}
