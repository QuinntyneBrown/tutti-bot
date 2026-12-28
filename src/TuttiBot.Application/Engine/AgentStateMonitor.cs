namespace TuttiBot.Application.Engine;

/// <summary>
/// Whether the agent can work, read from the saved jobs and so the same after a restart (L2-059). While it cannot,
/// nothing is started that the owner did not ask for.
/// </summary>
public sealed class AgentStateMonitor(IAgentStateStore jobs, TimeProvider clock)
{
    private const int Failures = 3;

    // No job waits after a failure, so nothing would tell that the agent works again.
    private static readonly TimeSpan FailurePause = TimeSpan.FromMinutes(60);

    private AgentPause? known;
    private bool seen;

    /// <summary>Null while the agent works, as far as is known.</summary>
    public AgentPause? Pause
    {
        get
        {
            var now = clock.GetUtcNow();
            var pause = jobs.Waiting(now)
                ?? (jobs.FailedInARow(Failures) is { } last && now - last.At < FailurePause ? new(false, last.Summary) : null);
            seen |= pause is not null;
            return pause;
        }
    }

    /// <summary>
    /// Whether the pause is another one than at the last call, also if one was read and ended in between. It can end by
    /// the time alone, which no saved change tells.
    /// </summary>
    public bool Changed()
    {
        var before = seen;
        var now = Pause;
        var changed = now != known || (now is null && before);
        (known, seen) = (now, now is not null);
        return changed;
    }
}
