using TuttiBot.Application.Changes;
using TuttiBot.Application.Wake;
using TuttiBot.Domain;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Chat;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Chat;

/// <summary>Saves each message as it arrives and wakes the bot (L2-013). The host itself answers a progress question.</summary>
public sealed class ReceiveMessage(IChatStore chats, WakeQueue queue, ProgressReport progress, ChangeFeed changes, TimeProvider clock)
{
    /// <param name="receivedAs">Its ID on that channel, by which the same message is handled once.</param>
    public Receipt Handle(Bot bot, string text, MessageChannel channel, string? receivedAs = null)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new DomainException("text", "Write a message.");
        }

        var tooLong = text.Length > Message.TextLength;
        var message = new Message(Guid.NewGuid(), bot.Id, Sender.Owner, channel, text, clock.GetUtcNow(), TooLong: tooLong);
        var asksProgress = ProgressQuestion.Matches(text);
        var wakeUp = tooLong || asksProgress
            ? null
            : new WakeUp(Guid.NewGuid(), bot.Id, WakeOrigin.Message, WakeState.Pending, $"message:{message.Id:N}", message.At, message.Id);
        if (!chats.Add(message, wakeUp, receivedAs))
        {
            return new Receipt(message, null);
        }

        Message? reply = null;
        if (HostAnswer(bot, channel, tooLong, asksProgress) is { } answer)
        {
            reply = new Message(Guid.NewGuid(), bot.Id, Sender.Host, channel, answer, clock.GetUtcNow());
            chats.Add(reply);
        }
        else if (asksProgress)
        {
            reply = progress.Answer(bot.Id, channel);
        }

        changes.Publish("messages", bot.Id);
        if (wakeUp is not null)
        {
            queue.Enqueue(wakeUp);
        }

        return new Receipt(message, reply);
    }

    /// <summary>What the host says at once. The chat screen itself shows that a bot is paused; on WhatsApp nothing would.</summary>
    private static string? HostAnswer(Bot bot, MessageChannel channel, bool tooLong, bool asksProgress) => (channel, tooLong) switch
    {
        (MessageChannel.WhatsApp, true) =>
            $"That’s over {Message.TextLength:N0} characters. I saved it but haven’t read it. Please send a shorter part.",
        (_, true) => $"That message is too long. Send at most {Message.TextLength:N0} characters.",
        (MessageChannel.WhatsApp, _) when bot.Status == BotStatus.Paused && !asksProgress =>
            "I’m paused. Your message is saved; resume me in the app.",
        _ => null,
    };
}
