using System.Threading.Channels;

namespace TuttiBot.Application.Changes;

public sealed class ChangeFeed
{
    private readonly Lock gate = new();
    private readonly List<Channel<Change>> subscribers = [];

    public void Publish(string area, Guid? botId = null)
    {
        lock (gate)
        {
            foreach (var subscriber in subscribers)
            {
                subscriber.Writer.TryWrite(new Change(area, botId));
            }
        }
    }

    public Channel<Change> Subscribe()
    {
        var channel = Channel.CreateBounded<Change>(new BoundedChannelOptions(100) { FullMode = BoundedChannelFullMode.DropOldest });
        lock (gate)
        {
            subscribers.Add(channel);
        }

        return channel;
    }

    public void Unsubscribe(Channel<Change> channel)
    {
        lock (gate)
        {
            subscribers.Remove(channel);
        }
    }
}
