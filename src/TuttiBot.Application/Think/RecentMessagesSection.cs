using TuttiBot.Application.Chat;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Think;

public sealed class RecentMessagesSection(IChatStore chats) : IPromptSection
{
    public IEnumerable<PromptPart> Parts(Bot bot, WakeUp wakeUp) => chats
        .Page(new(bot.Id), null, 21)
        .Where(m => m.Id != wakeUp.MessageId && !m.TooLong)
        .TakeLast(20)
        .Select(m => new PromptPart(
            "Recent messages", $"{m.Sender}: {m.Text}", 20, m.Untrusted ? $"{m.Channel} message" : null));
}
