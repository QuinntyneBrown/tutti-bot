using System.Text.Json;
using Microsoft.Extensions.Logging;
using TuttiBot.Application.Changes;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

/// <summary>Decides each proposed action in C# and alone calls handlers (L2-033).</summary>
public sealed partial class ActionGate(
    IActionStore actions,
    IActionLog log,
    IPolicyStore policies,
    IApprovalStore approvals,
    IActionFiles files,
    ApprovalDrafter drafter,
    ActionKindRegistry kinds,
    IEnumerable<IActionHandler> handlers,
    ChangeFeed changes,
    ILogger<ActionGate> logger)
{
    public void Decide(Guid wakeUpId)
    {
        foreach (var action in actions.Unfinished(wakeUpId))
        {
            if (action.State == ActionState.Running)
            {
                Resume(action);
                continue;
            }

            var why = Refusal(action);
            if (why is not null)
            {
                LogRejected(logger, action.Id);
                log.Reject(action, why);
                continue;
            }

            var decision = TaintRule.Asks(action)
                ? PolicyDecision.Ask
                : policies.Find(action.BotId, action.Kind) ?? DefaultPolicy.For(action.Kind);
            if (decision == PolicyDecision.Ask)
            {
                approvals.Ask(drafter.Draft(action));
                changes.Publish("approvals", action.BotId);
            }
            else if (actions.TryTransition(action.Id, ActionState.Proposed, ActionState.Running))
            {
                Run(action with { State = ActionState.Running });
            }
        }
    }

    /// <summary>Calls the handler of a Running action, with the approved content if the owner was asked.</summary>
    public void Run(BotAction action)
    {
        if (approvals.Approved(action.Id) is not { } content)
        {
            Handler(action)?.Execute(action);
            return;
        }

        var approved = action with { Kind = content.Kind, Values = content.Values, Approved = true };
        // The values run from the approved copy, but files lie in a folder and may have changed since.
        if (files.Of(action.Id).SequenceEqual(content.Files))
        {
            Handler(approved)?.Execute(approved);
            return;
        }

        var again = approved with { Id = Guid.NewGuid(), State = ActionState.Waiting, Approved = false };
        files.Copy(action.Id, again.Id);
        approvals.AskAnew(action, again, drafter.Draft(again));
        changes.Publish("approvals", action.BotId);
    }

    /// <summary>Runs an action again that a stop left Running, if its handler says that is safe.</summary>
    public void Resume(BotAction action)
    {
        if (Handler(action) is { SafeToRepeat: true })
        {
            Run(action);
        }
    }

    private IActionHandler? Handler(BotAction action) => handlers.SingleOrDefault(handler => handler.Kind == action.Kind);

    private string? Refusal(BotAction action)
    {
        if (kinds.Find(action.Kind) is not { } kind)
        {
            return "The kind is not registered";
        }

        using var values = JsonDocument.Parse(action.Values);
        return kind.Refuse(values.RootElement, action.BotId) ?? (Handler(action) is null ? "The kind cannot run yet" : null);
    }

    [LoggerMessage(1, LogLevel.Warning, "Action {ActionId} was rejected")]
    private static partial void LogRejected(ILogger logger, Guid actionId);
}
