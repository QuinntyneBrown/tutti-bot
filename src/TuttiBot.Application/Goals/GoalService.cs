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

    /// <param name="place">Where it stands among the bot's goals, from 1; null leaves it there.</param>
    /// <returns>Null when the bot has no such goal.</returns>
    public Goal? Edit(
        Guid botId, Guid goalId, string? title, string? description, GoalStatus status, DateOnly? followUpOn, int? place)
    {
        if (bots.Find(botId) is not { } bot || goals.Find(botId, goalId) is not { } goal)
        {
            return null;
        }

        var edited = goal.Edit(title, description, status, followUpOn);
        if (!goals.TryUpdate(edited, place))
        {
            throw TooMany(bot.Name);
        }

        changes.Publish("bots", botId);
        return edited;
    }

    /// <summary>The owner has read the goal and its notes and takes them as their own.</summary>
    public bool Confirm(Guid botId, Guid goalId)
    {
        var confirmed = goals.Confirm(botId, goalId);
        if (confirmed)
        {
            changes.Publish("bots", botId);
        }

        return confirmed;
    }

    public bool Delete(Guid botId, Guid goalId)
    {
        var deleted = goals.Delete(botId, goalId);
        if (deleted)
        {
            changes.Publish("bots", botId);
        }

        return deleted;
    }

    private static DomainException TooMany(string bot) => new(
        "status", $"{bot} already has {Goal.MostActive} active goals. Pause or finish one before adding another.");
}
