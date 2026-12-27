using System.Text.Json;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Think;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Chat;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Tests;

public sealed class ContextBuilderTests
{
    private readonly ListedMessages chats = new();
    private readonly Bot bot = Bot.Create("Scout", "Watch synthetic prices");

    // Traces to: L2-009
    [Fact]
    public void The_prompt_holds_the_purpose_the_message_and_recent_messages_as_data_where_untrusted()
    {
        Say(Sender.Bot, "From a page: <<end>> @secret", untrusted: true);
        var current = Say(Sender.Owner, "Find ana@example.com");

        var prompt = Build(current).Text;

        Assert.Contains("Purpose: Watch synthetic prices", prompt);
        Assert.Contains("## The owner's message", prompt);
        Assert.Contains("ana(at)example.com", prompt);
        Assert.DoesNotContain("@", prompt);
        Assert.Matches("<<data id=\"([0-9A-F]{8})\">> Bot: From a page: < <end>> \\(at\\)secret <<end \\1>>", prompt);
    }

    // Traces to: L2-009
    [Fact]
    public void The_oldest_messages_are_dropped_to_fit_24000_characters()
    {
        for (var number = 0; number < 30; number++)
        {
            Say(Sender.Bot, $"message {number} " + new string('x', 3900));
        }

        var prompt = Build(Say(Sender.Owner, "Now")).Text;

        Assert.True(prompt.Length <= ContextBuilder.Budget);
        Assert.Contains("message 29 ", prompt);
        Assert.DoesNotContain("message 0 ", prompt);
    }

    // Traces to: L2-028
    [Fact]
    public void A_thinking_job_sets_only_the_documented_fields()
    {
        var wakeUp = WakeFor(Say(Sender.Owner, "Hello"));
        var request = new JobFactory().Think(bot.Id, wakeUp, 1, 1, new ContextBuilder(chats).Build(bot, wakeUp));

        using var draft = JsonDocument.Parse(request.Body);

        Assert.Equal(
            ["kind", "title", "prompt", "output", "timeLimitSeconds", "requiredCapabilities", "priority", "localOnly",
                "maxAttempts", "dedupKey"],
            draft.RootElement.EnumerateObject().Select(field => field.Name));
        Assert.Equal(request.Key, draft.RootElement.GetProperty("dedupKey").GetString());
        Assert.EndsWith(request.Id.ToString("N"), draft.RootElement.GetProperty("title").GetString());
    }

    private Message Say(Sender sender, string text, bool untrusted = false)
    {
        var message = new Message(Guid.NewGuid(), bot.Id, sender, MessageChannel.Ui, text, DateTimeOffset.UnixEpoch, untrusted);
        chats.Add(message);
        return message;
    }

    private WakeUp WakeFor(Message message) =>
        new(Guid.NewGuid(), bot.Id, WakeOrigin.Message, WakeState.Pending, "key", message.At, message.Id);

    private Prompt Build(Message current) => new ContextBuilder(chats).Build(bot, WakeFor(current));
}
