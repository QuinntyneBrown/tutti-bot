using TuttiBot.Application;

namespace TuttiBot.Testing;

/// <summary>Stops the work once at the named boundary, as a crash would.</summary>
public sealed class ThrowingCrashPoint(string at) : ICrashPoint
{
    private readonly TaskCompletionSource reached = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private int thrown;

    public Task Reached => reached.Task;

    public void Reach(string name)
    {
        if (name == at && Interlocked.Exchange(ref thrown, 1) == 0)
        {
            reached.SetResult();
            throw new InvalidOperationException($"Stopped at {name}.");
        }
    }
}
