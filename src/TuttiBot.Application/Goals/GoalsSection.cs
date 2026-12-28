using System.Globalization;
using TuttiBot.Application.Think;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Goals;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Goals;

/// <summary>Every active goal of the bot. None is ever left out for length.</summary>
public sealed class GoalsSection(IGoalStore goals) : IPromptSection
{
    public IEnumerable<PromptPart> Parts(Bot bot, WakeUp wakeUp) => goals.List(bot.Id)
        .Where(goal => goal.Status == GoalStatus.Active)
        .Select(goal => new PromptPart("Your goals", Line(goal), Source: goal.Untrusted ? "goal" : null));

    private static string Line(Goal goal)
    {
        var description = goal.Description.Length > 0 ? $": {goal.Description}" : "";
        var followUp = goal.FollowUpOn is { } on
            ? $" (follow up on {on.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)})"
            : "";
        return $"- [{goal.Id}] {goal.Title}{description}{followUp}";
    }
}
