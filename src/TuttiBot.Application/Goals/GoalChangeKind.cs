using System.Globalization;
using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Domain.Goals;

namespace TuttiBot.Application.Goals;

public sealed class GoalChangeKind(IGoalStore goals) : IActionKind
{
    public const string Name = "goal.change";

    public string Kind => Name;

    public string Use =>
        """{"goalId":"…","title":"…","description":"…","status":"Active|Paused|Done","followUpOn":"YYYY-MM-DD"|null} changes one of your goals. Give only the fields to change.""";

    public string? Refuse(JsonElement values) => FieldRule.Refuse(
        values,
        new FieldRule("goalId", FieldRule.IsId),
        FieldRule.Text("title", Goal.TitleLength, required: false),
        new FieldRule("description", value => value.ValueKind == JsonValueKind.String && value.GetString()!.Length <= Goal.DescriptionLength, false),
        new FieldRule("status", value => value.ValueKind == JsonValueKind.String && Enum.GetNames<GoalStatus>().Contains(value.GetString()), false),
        new FieldRule("followUpOn", value => value.ValueKind == JsonValueKind.Null || IsDay(value), false))
        ?? (values.EnumerateObject().Count() == 1 ? "Nothing to change" : null);

    public string? Refuse(JsonElement values, Guid botId) => Refuse(values)
        ?? (goals.Find(botId, new GoalChange(values).GoalId) is null ? "The bot has no such goal" : null);

    private static bool IsDay(JsonElement value) => value.ValueKind == JsonValueKind.String
        && DateOnly.TryParseExact(value.GetString(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
}
