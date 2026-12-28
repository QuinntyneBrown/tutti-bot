using TuttiBot.Application.Bots;
using TuttiBot.Application.Chat;
using TuttiBot.Application.Secrets;
using TuttiBot.Domain.Chat;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Tests;

/// <summary>A chat store over a list.</summary>
internal sealed class ListedMessages : IChatStore, ISecretStore
{
    public (string Name, string Value)? Secret { get; init; }

    public string? Get(string name) => name == Secret?.Name ? Secret?.Value : null;

    public void Set(string name, string value) { }

    public void Delete(string name) { }

    public List<Message> Messages { get; } = [];

    public bool Add(Message message, WakeUp? wakeUp = null, string? receivedAs = null)
    {
        Messages.Add(message);
        return true;
    }

    public MessageChannel? ChannelOf(Guid id) => Messages.SingleOrDefault(message => message.Id == id)?.Channel;

    public IReadOnlyList<Message> Page(BotScope scope, Guid? before, int limit) =>
        Messages.Where(message => message.BotId == scope.BotId).TakeLast(limit).ToList();

    public IReadOnlyList<Message> ForPrompt(BotScope scope, int count) => Page(scope, null, count);

    public Message? LatestNews() => Messages.LastOrDefault(message => message.Sender == Sender.Bot || message.Notice is not (null or NoticeKind.Plain));

    public Message? Find(BotScope scope, Guid id) => Messages.SingleOrDefault(m => m.Id == id && m.BotId == scope.BotId);
}
