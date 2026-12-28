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

    /// <summary>Deletes the goal and its notes. False when the bot has no such goal.</summary>
    bool Delete(Guid botId, Guid goalId);
}
