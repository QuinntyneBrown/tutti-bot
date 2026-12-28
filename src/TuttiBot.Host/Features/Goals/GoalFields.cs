using TuttiBot.Domain.Goals;

namespace TuttiBot.Host.Features.Goals;

public sealed record GoalFields(string? Title, string? Description, GoalStatus Status, DateOnly? FollowUpOn);
