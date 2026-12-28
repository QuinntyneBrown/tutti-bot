using TuttiBot.Domain.Goals;

namespace TuttiBot.Host.Features.Goals;

/// <param name="Place">Where the goal stands among the bot's, from 1; only an edit uses it.</param>
public sealed record GoalFields(string? Title, string? Description, GoalStatus Status, DateOnly? FollowUpOn, int? Place);
