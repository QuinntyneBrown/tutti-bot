using TuttiBot.Application;

namespace TuttiBot.Testing;

/// <summary>Stops the work once, or every time, at the named boundary, as a crash would.</summary>
public sealed class ThrowingCrashPoint(string at, bool everyTime = false, int after = 0) : ICrashPoint
{
    private readonly TaskCompletionSource reached = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private int passed;
    private int thrown;

    public Task Reached => reached.Task;

    public void Reach(string name)
    {
        if (name == at && Interlocked.Increment(ref passed) > after && (Interlocked.Exchange(ref thrown, 1) == 0 || everyTime))
        {
            reached.TrySetResult();
            throw new InvalidOperationException($"Stopped at {name}.");
        }
    }
}
