using Microsoft.Extensions.Logging;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

/// <summary>
/// Decides each proposed action in C#. Only <c>message.owner</c> runs without asking. Until approvals exist,
/// every other kind fails here, so that no handler for it can be reached (L2-033).
/// </summary>
public sealed partial class ActionGate(IActionStore actions, IEnumerable<IActionHandler> handlers, ILogger<ActionGate> logger)
{
    private const string RunsFreely = "message.owner";

    public void Decide(Guid wakeUpId)
    {
        foreach (var action in actions.Proposed(wakeUpId))
        {
            var handler = action.Kind == RunsFreely ? handlers.SingleOrDefault(h => h.Kind == action.Kind) : null;
            if (handler is null)
            {
                LogRefused(logger, action.Id);
                actions.SetState(action.Id, ActionState.Failed);
                continue;
            }

            handler.Execute(action);
        }
    }

    [LoggerMessage(1, LogLevel.Warning, "Action {ActionId} has a kind that cannot run yet")]
    private static partial void LogRefused(ILogger logger, Guid actionId);
}
