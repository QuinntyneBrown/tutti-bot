using TuttiBot.Application.Wake;

namespace TuttiBot.Application.Recovery;

/// <summary>Queues the wake-ups that are not done, in the order they were saved.</summary>
public sealed class WakeUpsStep(WakeQueue queue, IWakeStore wakes) : IRecoveryStep
{
    public int Order => 60;

    public void Run() => queue.Reload(wakes);
}
