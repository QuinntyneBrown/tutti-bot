using Microsoft.Extensions.Time.Testing;

namespace TuttiBot.Testing;

/// <summary>
/// A controllable clock that also moves with real time, so that due times pass while a test can jump ahead.
/// </summary>
public sealed class ClockPump : IDisposable
{
    private static readonly TimeSpan Tick = TimeSpan.FromMilliseconds(50);
    private readonly ITimer timer;

    public ClockPump()
    {
        Clock = new FakeTimeProvider(DateTimeOffset.UtcNow);
        timer = TimeProvider.System.CreateTimer(_ => Clock.Advance(Tick), null, Tick, Tick);
    }

    public FakeTimeProvider Clock { get; }

    public void Dispose() => timer.Dispose();
}
