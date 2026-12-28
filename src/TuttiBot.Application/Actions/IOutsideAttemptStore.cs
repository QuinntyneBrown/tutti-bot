using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Chat;

namespace TuttiBot.Application.Actions;

/// <summary>The one attempt that each outside action gets, saved before its effect.</summary>
public interface IOutsideAttemptStore
{
    /// <summary>False if the action no longer runs or was attempted before.</summary>
    bool TryBegin(BotAction action);

    /// <summary>Running actions whose attempt began and never ended.</summary>
    IReadOnlyList<BotAction> Open();

    /// <summary>Failed actions with an unclear outcome that were not tried again, the last one first.</summary>
    IReadOnlyList<BotAction> Unclear();

    /// <summary>Takes back an attempt during which surely nothing happened.</summary>
    void Forget(Guid actionId);

    /// <summary>Ends the attempt, its action and, if there is something to say, tells the owner, all in one transaction and only once.</summary>
    bool End(Guid actionId, OutsideOutcome outcome, Message? say);
}
