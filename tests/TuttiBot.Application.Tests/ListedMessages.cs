using TuttiBot.Application.Bots;
using TuttiBot.Application.Chat;
using TuttiBot.Domain.Chat;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Tests;

/// <summary>A chat store over a list.</summary>
internal sealed class ListedMessages : IChatStore
{
    public List<Message> Messages { get; } = [];

    public void Add(Message message, WakeUp? wakeUp = null) => Messages.Add(message);

    public IReadOnlyList<Message> Page(BotScope scope, Guid? before, int limit) =>
        Messages.Where(message => message.BotId == scope.BotId).TakeLast(limit).ToList();

    public Message? Find(BotScope scope, Guid id) => Messages.SingleOrDefault(m => m.Id == id && m.BotId == scope.BotId);
}
