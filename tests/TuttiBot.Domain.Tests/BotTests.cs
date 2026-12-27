using TuttiBot.Domain.Bots;

namespace TuttiBot.Domain.Tests;

public sealed class BotTests
{
    // Traces to: L2-001
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void A_bot_needs_a_name(string name) =>
        Assert.Throws<DomainException>(() => Bot.Create(name, "Watch synthetic prices"));

    // Traces to: L2-001
    [Fact]
    public void A_name_is_at_most_60_characters_and_a_purpose_at_most_2000()
    {
        Assert.Equal(60, Bot.Create(new string('a', 60), new string('p', 2000)).Name.Length);
        Assert.Throws<DomainException>(() => Bot.Create(new string('a', 61), "p"));
        Assert.Throws<DomainException>(() => Bot.Create("Scout", new string('p', 2001)));
    }

    // Traces to: L2-011
    [Fact]
    public void A_new_bot_is_active_with_the_default_limits()
    {
        var bot = Bot.Create(" Scout ", "Watch synthetic prices");

        Assert.Equal("Scout", bot.Name);
        Assert.Equal(BotStatus.Active, bot.Status);
        Assert.Equal((8, 200, 5), (bot.Limits.StepsPerWakeUp, bot.Limits.DailyCalls, bot.Limits.HeartbeatMinutes));
    }
}
