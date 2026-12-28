using System.Globalization;
using System.Text.Json;
using TuttiBot.Domain.Goals;

namespace TuttiBot.Application.Goals;

/// <summary>The fields a bot wants to change on one of its goals. A field it does not name stays as it is.</summary>
public sealed class GoalChange(JsonElement values)
{
    public Guid GoalId => values.GetProperty("goalId").GetGuid();

    /// <exception cref="Domain.DomainException">The result would not be a valid goal.</exception>
    public Goal Of(Goal goal) => goal.Edit(
        Text("title") ?? goal.Title,
        Text("description") ?? goal.Description,
        Text("status") is { } status ? Enum.Parse<GoalStatus>(status) : goal.Status,
        !values.TryGetProperty("followUpOn", out _) ? goal.FollowUpOn
            : Text("followUpOn") is { } day ? DateOnly.ParseExact(day, "yyyy-MM-dd", CultureInfo.InvariantCulture) : null);

    private string? Text(string name) => values.TryGetProperty(name, out var value) ? value.GetString() : null;
}
