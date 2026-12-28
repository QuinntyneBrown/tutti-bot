using TuttiBot.Application.Wake;
using TuttiBot.Domain.Chat;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Chat;

/// <summary>Where the owner asked for what a wake-up does, so that the answer goes there too (L2-045).</summary>
public sealed class ConversationChannel(IWakeStore wakes, IChatStore chats)
{
    public MessageChannel Of(WakeUp? wakeUp)
    {
        // A job's result wakes the bot anew, so the question is that of the wake-up which started the job.
        while (wakeUp is { MessageId: null })
        {
            wakeUp = wakeUp.Changes.Select(change => change.Job?.WakeUpId).FirstOrDefault(id => id is not null) is { } asked
                ? wakes.Find(asked)
                : null;
        }

        return wakeUp?.MessageId is { } message && chats.ChannelOf(message) is { } channel ? channel : MessageChannel.Ui;
    }
}
