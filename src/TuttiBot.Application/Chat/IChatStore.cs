using TuttiBot.Application.Bots;
using TuttiBot.Domain.Chat;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Chat;

public interface IChatStore
{
    /// <summary>Saves a message and, in the same transaction, the wake-up it raises.</summary>
    void Add(Message message, WakeUp? wakeUp = null);

    /// <summary>The messages before <paramref name="before"/>, or the newest, oldest first.</summary>
    IReadOnlyList<Message> Page(BotScope scope, Guid? before, int limit);

    /// <summary>The newest message that a bot wrote in its chat.</summary>
    Message? LatestReply();

    /// <summary>The newest messages for a prompt, oldest first, without those that a deleted memory came from.</summary>
    IReadOnlyList<Message> ForPrompt(BotScope scope, int count);

    Message? Find(BotScope scope, Guid id);
}
