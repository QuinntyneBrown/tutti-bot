using TuttiBot.Domain.Goals;

namespace TuttiBot.Host.Features.Goals;

public sealed record GoalView(Guid Id, string Title, string Description, GoalStatus Status, DateOnly? FollowUpOn)
{
    public static GoalView Of(Goal goal) => new(goal.Id, goal.Title, goal.Description, goal.Status, goal.FollowUpOn);
}
