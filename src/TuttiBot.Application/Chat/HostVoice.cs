using TuttiBot.Application.Changes;
using TuttiBot.Domain.Chat;

namespace TuttiBot.Application.Chat;

/// <summary>Tells the owner something in a bot's chat in the host's own fixed words, without a model.</summary>
public sealed class HostVoice(IChatStore chats, ChangeFeed changes, TimeProvider clock)
{
    public void Say(Guid botId, string text, NoticeKind kind = NoticeKind.Plain, MessageChannel channel = MessageChannel.Ui)
    {
        chats.Add(new Message(Guid.NewGuid(), botId, Sender.Host, channel, text, clock.GetUtcNow()) { Notice = kind });
        changes.Publish("messages", botId);
    }
}
