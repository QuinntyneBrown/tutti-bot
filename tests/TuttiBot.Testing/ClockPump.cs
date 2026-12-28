using System.Diagnostics;
using Microsoft.Extensions.Time.Testing;

namespace TuttiBot.Testing;

/// <summary>
/// A controllable clock that also moves with real time, so that due times pass while a test can jump ahead.
/// </summary>
public sealed class ClockPump : IDisposable
{
    private static readonly TimeSpan Tick = TimeSpan.FromMilliseconds(50);
    private readonly Lock one = new();
    private readonly Stopwatch real = Stopwatch.StartNew();
    private readonly ITimer timer;
    private TimeSpan passed;

    public ClockPump()
    {
        Clock = new FakeTimeProvider(DateTimeOffset.UtcNow);
        timer = TimeProvider.System.CreateTimer(_ => Pass(), null, Tick, Tick);
    }

    public FakeTimeProvider Clock { get; }

    // By what really passed: on a busy computer the timer is late.
    private void Pass()
    {
        TimeSpan by;
        lock (one)
        {
            by = real.Elapsed - passed;
            passed += by;
        }

        Clock.Advance(by);
    }

    public void Dispose() => timer.Dispose();
}
