namespace TuttiBot.Infrastructure.Channels;

/// <summary>How long to wait before starting the sidecar again: 1 s doubling to 5 min.</summary>
public sealed class RestartDelay
{
    private static readonly TimeSpan First = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan Longest = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan SteadyRun = TimeSpan.FromMinutes(10);
    private TimeSpan next = First;

    public TimeSpan After(TimeSpan ran)
    {
        if (ran >= SteadyRun)
        {
            next = First;
        }

        var delay = next;
        next = TimeSpan.FromTicks(Math.Min(next.Ticks * 2, Longest.Ticks));
        return delay;
    }
}
