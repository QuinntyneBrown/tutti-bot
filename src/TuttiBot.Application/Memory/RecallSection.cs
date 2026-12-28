using TuttiBot.Application.Chat;
using TuttiBot.Application.Think;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Memory;

/// <summary>What the bot remembers about the owner's message or the changes that woke it. The least similar goes first.</summary>
public sealed class RecallSection(RecallService recall, IChatStore chats) : IPromptSection
{
    private const int FirstToKeep = 3;

    public IEnumerable<PromptPart> Parts(Bot bot, WakeUp wakeUp)
    {
        var scope = new Bots.BotScope(bot.Id);
        var message = wakeUp.MessageId is { } id ? chats.Find(scope, id)?.Text : null;
        var about = string.Join('\n', wakeUp.Changes.Select(change => change.Text).Prepend(message));
        return recall.Recall(scope, about).Select((memory, place) => new PromptPart(
            "What you remember about this", $"- {memory.Text}", FirstToKeep + place, memory.Untrusted ? "memory" : null));
    }
}
