using System.Collections.Concurrent;
using System.Threading.Channels;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Wake;

/// <summary>One in-memory channel for each bot, backed by the wake_ups table (L2-007).</summary>
public sealed class WakeQueue
{
    private readonly ConcurrentDictionary<Guid, Channel<Guid>> channels = new();
    private readonly Channel<Guid> bots = Channel.CreateUnbounded<Guid>();

    /// <summary>Each bot that got its first wake-up, so that a runner can be started for it.</summary>
    public ChannelReader<Guid> NewBots => bots.Reader;

    public ChannelReader<Guid> For(Guid botId) => Of(botId).Reader;

    /// <summary>Queues a wake-up that is already saved.</summary>
    public void Enqueue(WakeUp wakeUp) => Of(wakeUp.BotId).Writer.TryWrite(wakeUp.Id);

    public void Reload(IWakeStore wakes)
    {
        foreach (var wakeUp in wakes.Open())
        {
            Enqueue(wakeUp);
        }
    }

    private Channel<Guid> Of(Guid botId)
    {
        var created = Channel.CreateUnbounded<Guid>();
        var channel = channels.GetOrAdd(botId, created);
        if (ReferenceEquals(channel, created))
        {
            bots.Writer.TryWrite(botId);
        }

        return channel;
    }
}
