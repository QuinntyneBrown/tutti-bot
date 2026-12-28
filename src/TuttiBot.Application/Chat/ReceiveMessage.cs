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
    public Receipt Handle(Bot bot, string text, MessageChannel channel)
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
        chats.Add(message, wakeUp);

        Message? reply = null;
        if (tooLong)
        {
            var asked = $"That message is too long. Send at most {Message.TextLength:N0} characters.";
            reply = new Message(Guid.NewGuid(), bot.Id, Sender.Host, channel, asked, clock.GetUtcNow());
            chats.Add(reply);
        }

        if (asksProgress)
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
}
