using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Chat;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Goals;

/// <summary>Changes the named fields of a goal, once.</summary>
public sealed class GoalChangeHandler(
    IActionStore actions, IGoalStore goals, HostVoice voice, ChangeFeed changes, TimeProvider clock) : IActionHandler
{
    public string Kind => GoalChangeKind.Name;

    // The goal and the end of the action are saved together, so a Running one has changed nothing.
    public bool SafeToRepeat => true;

    public void Execute(BotAction action)
    {
        using var values = JsonDocument.Parse(action.Values);
        var change = new GoalChange(values.RootElement);
        if (goals.Find(action.BotId, change.GoalId) is { } goal
            && goals.TryChange(
                change.Of(goal) with { Untrusted = goal.Untrusted || (action.Tainted && !action.Approved) }, action.Id, clock.GetUtcNow()))
        {
            changes.Publish("bots", action.BotId);
        }
        else if (actions.TryTransition(action.Id, ActionState.Running, ActionState.Failed))
        {
            voice.Say(action.BotId, "The goal was not changed. It is gone, or there are already 10 active goals.");
        }
    }
}
