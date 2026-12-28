using TuttiBot.Domain.Goals;

namespace TuttiBot.Application.Goals;

public interface IGoalStore
{
    /// <summary>In the owner's order.</summary>
    IReadOnlyList<Goal> List(Guid botId);

    /// <summary>Adds a goal at the end. False, saving nothing, when it would be one active goal too many.</summary>
    bool TryAdd(Goal goal);

    /// <summary>Saves the owner's fields and, when given, its place from 1. False as for <see cref="TryAdd"/>.</summary>
    bool TryUpdate(Goal goal, int? place);

    /// <summary>Takes the outside mark off the goal and its notes. False when the bot has no such goal.</summary>
    bool Confirm(Guid botId, Guid goalId);

    /// <summary>Deletes the goal and its notes. False when the bot has no such goal.</summary>
    bool Delete(Guid botId, Guid goalId);

    Goal? Find(Guid botId, Guid goalId);

    /// <summary>
    /// Saves a goal the bot changed and marks its action as done, in one transaction. False, changing nothing, as for
    /// <see cref="TryAdd"/> or when the goal or the running action is gone.
    /// </summary>
    bool TryChange(Goal goal, Guid actionId, DateTimeOffset at);

    /// <summary>The newest notes of each goal of the bot, oldest first.</summary>
    IReadOnlyList<GoalNote> Notes(Guid botId, int perGoal);

    /// <summary>
    /// Adds the note once and marks the action with its ID as done, in one transaction. False when the bot has no such goal.
    /// </summary>
    bool TryAddNote(Guid botId, GoalNote note);
}
