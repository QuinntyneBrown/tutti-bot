using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Chat;

namespace TuttiBot.Application.Actions;

public interface IActionStore
{
    IReadOnlyList<BotAction> Proposed(Guid wakeUpId);

    void SetState(Guid actionId, ActionState state);

    /// <summary>Saves the reply of an action and marks it done, in one transaction and only once.</summary>
    void CompleteWithMessage(Guid actionId, Message message);
}
