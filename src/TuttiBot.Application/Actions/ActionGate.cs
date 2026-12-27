using System.Text.Json;
using Microsoft.Extensions.Logging;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

/// <summary>Decides each proposed action in C# and alone calls handlers (L2-033).</summary>
public sealed partial class ActionGate(
    IActionStore actions,
    IActionLog log,
    ActionKindRegistry kinds,
    IEnumerable<IActionHandler> handlers,
    ILogger<ActionGate> logger)
{
    public void Decide(Guid wakeUpId)
    {
        foreach (var action in actions.Proposed(wakeUpId))
        {
            var handler = handlers.SingleOrDefault(h => h.Kind == action.Kind);
            var why = Refusal(action, handler);
            if (why is not null)
            {
                LogRejected(logger, action.Id);
                log.Reject(action, why);
                continue;
            }

            handler!.Execute(action);
        }
    }

    private string? Refusal(BotAction action, IActionHandler? handler)
    {
        if (kinds.Find(action.Kind) is not { } kind)
        {
            return "The kind is not registered";
        }

        // Until approvals exist, a kind that does not run by default is rejected.
        using var values = JsonDocument.Parse(action.Values);
        return kind.Refuse(values.RootElement)
            ?? (handler is null || !kind.RunsByDefault ? "The kind cannot run yet" : null);
    }

    [LoggerMessage(1, LogLevel.Warning, "Action {ActionId} was rejected")]
    private static partial void LogRejected(ILogger logger, Guid actionId);
}
