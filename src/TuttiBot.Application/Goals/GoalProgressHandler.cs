using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Changes;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Goals;

namespace TuttiBot.Application.Goals;

/// <summary>Adds a dated note to a goal and changes nothing else of it.</summary>
public sealed class GoalProgressHandler(IActionStore actions, IGoalStore goals, ChangeFeed changes, TimeProvider clock) : IActionHandler
{
    public string Kind => GoalProgressKind.Name;

    // The note has the ID of its action, so a second run adds nothing more.
    public bool SafeToRepeat => true;

    public void Execute(BotAction action)
    {
        using var values = JsonDocument.Parse(action.Values);
        var note = new GoalNote(
            action.Id, values.RootElement.GetProperty("goalId").GetGuid(), clock.GetUtcNow(),
            values.RootElement.GetProperty("note").GetString()!.Trim(), action.Tainted);
        if (!goals.TryAddNote(action.BotId, note))
        {
            actions.TryTransition(action.Id, ActionState.Running, ActionState.Failed);
        }

        changes.Publish("bots", action.BotId);
    }
}
