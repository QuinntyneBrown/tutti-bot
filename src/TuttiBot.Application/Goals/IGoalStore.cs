using TuttiBot.Domain.Goals;

namespace TuttiBot.Application.Goals;

public interface IGoalStore
{
    /// <summary>In the owner's order.</summary>
    IReadOnlyList<Goal> List(Guid botId);

    /// <summary>Adds a goal at the end. False, saving nothing, when it would be one active goal too many.</summary>
    bool TryAdd(Goal goal);
}
