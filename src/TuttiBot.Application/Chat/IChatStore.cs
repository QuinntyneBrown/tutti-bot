using TuttiBot.Application.Bots;
using TuttiBot.Domain.Chat;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Chat;

public interface IChatStore
{
    /// <summary>Saves a message and, in the same transaction, the wake-up it raises.</summary>
    /// <param name="receivedAs">Its ID on the channel it came from. False if that was handled before; nothing is saved then.</param>
    bool Add(Message message, WakeUp? wakeUp = null, string? receivedAs = null);

    /// <summary>The messages before <paramref name="before"/>, or the newest, oldest first.</summary>
    IReadOnlyList<Message> Page(BotScope scope, Guid? before, int limit);

    /// <summary>The newest message that a bot wrote in its chat, or notice of the host that is not plain.</summary>
    Message? LatestNews();

    /// <summary>The newest messages for a prompt, oldest first, without those that a deleted memory came from.</summary>
    IReadOnlyList<Message> ForPrompt(BotScope scope, int count);

    /// <summary>The channel a message was written on, whichever bot it was for.</summary>
    MessageChannel? ChannelOf(Guid id);

    Message? Find(BotScope scope, Guid id);
}
