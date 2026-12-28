using System.Text.Json;
using TuttiBot.Application.Actions;

namespace TuttiBot.Application.Goals;

public sealed class GoalProgressKind(IGoalStore goals) : IActionKind
{
    public const string Name = "goal.progress";

    public string Kind => Name;

    public string Use => """{"goalId":"…","note":"…"} notes progress on one of your goals, in at most 500 characters.""";

    public string? Refuse(JsonElement values) =>
        FieldRule.Refuse(values, new FieldRule("goalId", FieldRule.IsId), FieldRule.Text("note", 500));

    public string? Refuse(JsonElement values, Guid botId) => Refuse(values)
        ?? (goals.List(botId).Any(goal => goal.Id == values.GetProperty("goalId").GetGuid()) ? null : "The bot has no such goal");
}
