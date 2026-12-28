using TuttiBot.Application.Bots;
using TuttiBot.Application.Changes;
using TuttiBot.Domain;
using TuttiBot.Domain.Goals;

namespace TuttiBot.Application.Goals;

/// <summary>What the owner does to a bot's goals.</summary>
public sealed class GoalService(IGoalStore goals, IBotStore bots, ChangeFeed changes)
{
    /// <returns>Null when there is no such bot.</returns>
    public Goal? Add(Guid botId, string? title, string? description, GoalStatus status, DateOnly? followUpOn)
    {
        if (bots.Find(botId) is not { } bot)
        {
            return null;
        }

        var goal = Goal.Create(botId, title, description, status, followUpOn);
        if (!goals.TryAdd(goal))
        {
            throw TooMany(bot.Name);
        }

        changes.Publish("bots", botId);
        return goal;
    }

    private static DomainException TooMany(string bot) => new(
        "status", $"{bot} already has {Goal.MostActive} active goals. Pause or finish one before adding another.");
}
