using TuttiBot.Application.Chat;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Chat;

namespace TuttiBot.Application.Actions;

public interface IActionStore
{
    BotAction? Find(Guid actionId);

    /// <summary>Proposed and Running actions, in order.</summary>
    IReadOnlyList<BotAction> Unfinished(Guid wakeUpId);

    /// <summary>The wake-up's done actions of one kind, in order.</summary>
    IReadOnlyList<BotAction> Done(Guid wakeUpId, string kind);

    /// <summary>Running actions of every bot, in order.</summary>
    IReadOnlyList<BotAction> Running();

    /// <summary>False, changing nothing, if not allowed or no longer <paramref name="from"/>.</summary>
    bool TryTransition(Guid actionId, ActionState from, ActionState to);

    /// <summary>Saves the reply of an action with its timing and marks it done, in one transaction and only once.</summary>
    void CompleteWithMessage(Guid actionId, Message message, ReplyTiming? timing = null);
}
