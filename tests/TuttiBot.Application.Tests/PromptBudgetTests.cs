using TuttiBot.Application.Secrets;
using TuttiBot.Domain;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Chat;

namespace TuttiBot.Application.Tests;

public sealed class PromptBudgetTests
{
    private readonly Bot bot = Bot.Create("Scout", "synthetic-key");

    // Traces to: L2-009
    [Theory]
    [InlineData(SecretNames.TuttiToken)]
    [InlineData(SecretNames.WhatsAppStateKey)]
    public void A_prompt_that_holds_a_stored_secret_is_refused(string name) =>
        Assert.Throws<DomainException>(() => Build(new() { Secret = (name, bot.Purpose) }));

    // Traces to: L2-009
    [Fact]
    public void History_that_holds_a_stored_secret_is_left_out()
    {
        ListedMessages chats = new() { Secret = (SecretNames.TuttiToken, "k3y") };
        chats.Add(new(Guid.NewGuid(), bot.Id, Sender.Owner, MessageChannel.Ui, "k3y", default));
        chats.Add(new(Guid.NewGuid(), bot.Id, Sender.Owner, MessageChannel.Ui, "kept", default));

        var text = Build(chats);

        Assert.DoesNotContain("k3y", text);
        Assert.Contains("kept", text);
    }

    private string Build(ListedMessages chats) =>
        ContextBuilderTests.Builder(chats).Build(bot, new(default, bot.Id, default, default, "k", default)).Text;
}
