using TuttiBot.Application.Changes;

namespace TuttiBot.Application.Engine;

/// <summary>What the last call to Tutti showed, for the health screen and the banners.</summary>
public sealed class EngineStatus(ChangeFeed changes, TimeProvider clock)
{
    public EngineState State { get; private set; }

    public DateTimeOffset? CheckedAt { get; private set; }

    public void Report(EngineState state)
    {
        CheckedAt = clock.GetUtcNow();
        if (State != state)
        {
            State = state;
            changes.Publish("health");
        }
    }
}
