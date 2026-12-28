using TuttiBot.Application.Actions;

namespace TuttiBot.Application.Recovery;

/// <summary>Runs the actions whose handler had not finished, where that is safe.</summary>
public sealed class RunningActionsStep(IActionStore actions, ActionGate gate) : IRecoveryStep
{
    public int Order => 50;

    public void Run()
    {
        foreach (var action in actions.Running())
        {
            gate.Resume(action);
        }
    }
}
