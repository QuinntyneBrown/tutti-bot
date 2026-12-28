using TuttiBot.Application.Recovery;

namespace TuttiBot.Application.Actions;

/// <summary>Ends the outside actions that a stop cut off. Whether they happened is not known (L2-038).</summary>
public sealed class UnclearRecoveryStep(IOutsideAttemptStore attempts, OutsideActions outside, IEnumerable<IActionHandler> handlers) : IRecoveryStep
{
    public int Order => 20;

    public void Run()
    {
        foreach (var action in attempts.Open())
        {
            outside.EndUnclear(action, handlers.SingleOrDefault(handler => handler.Kind == action.Kind)?.What ?? "An action");
        }
    }
}
