using System.Text.Json;
using Microsoft.Extensions.Logging;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

/// <summary>Decides each proposed action in C# and alone calls handlers (L2-033).</summary>
public sealed partial class ActionGate(
    IActionStore actions,
    IActionLog log,
    IPolicyStore policies,
    ActionKindRegistry kinds,
    IEnumerable<IActionHandler> handlers,
    ILogger<ActionGate> logger)
{
    public void Decide(Guid wakeUpId)
    {
        foreach (var action in actions.Unfinished(wakeUpId))
        {
            var handler = handlers.SingleOrDefault(h => h.Kind == action.Kind);
            if (action.State == ActionState.Running)
            {
                // Left by a stop.
                if (handler is { SafeToRepeat: true })
                {
                    handler.Execute(action);
                }

                continue;
            }

            var why = Refusal(action, handler);
            if (why is not null)
            {
                LogRejected(logger, action.Id);
                log.Reject(action, why);
                continue;
            }

            var decision = policies.Find(action.BotId, action.Kind) ?? DefaultPolicy.For(action.Kind);
            var next = decision == PolicyDecision.Run ? ActionState.Running : ActionState.Waiting;
            if (actions.TryTransition(action.Id, ActionState.Proposed, next) && next == ActionState.Running)
            {
                handler!.Execute(action with { State = next });
            }
        }
    }

    private string? Refusal(BotAction action, IActionHandler? handler)
    {
        if (kinds.Find(action.Kind) is not { } kind)
        {
            return "The kind is not registered";
        }

        using var values = JsonDocument.Parse(action.Values);
        return kind.Refuse(values.RootElement) ?? (handler is null ? "The kind cannot run yet" : null);
    }

    [LoggerMessage(1, LogLevel.Warning, "Action {ActionId} was rejected")]
    private static partial void LogRejected(ILogger logger, Guid actionId);
}
