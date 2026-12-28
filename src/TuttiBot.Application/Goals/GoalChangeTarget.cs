using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Goals;

/// <summary>The goal as it is now, so that a request over an older version is shown again instead of run.</summary>
public sealed class GoalChangeTarget(IGoalStore goals) : IActionTarget
{
    public string Kind => GoalChangeKind.Name;

    public object? Current(BotAction action)
    {
        using var values = JsonDocument.Parse(action.Values);
        return goals.Find(action.BotId, new GoalChange(values.RootElement).GoalId) is { } goal
            ? new { title = goal.Title, description = goal.Description, status = $"{goal.Status}", followUpOn = goal.FollowUpOn }
            : null;
    }
}
