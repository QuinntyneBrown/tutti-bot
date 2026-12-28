using TuttiBot.Application.Bots;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Wake;

public interface IWakeStore
{
    WakeUp? Find(Guid id);

    /// <summary>The wake-ups still to be handled (Pending or Handling), oldest first.</summary>
    IReadOnlyList<WakeUp> Open();

    /// <summary>The wake-up of the owner's newest message to the bot.</summary>
    WakeUp? LastFromOwner(Guid botId);

    /// <summary>The wake-up in which a bot wrote the message.</summary>
    WakeUp? OfReply(Guid messageId);

    IReadOnlyList<WakeUp> Held(HeldReason reason);

    void SetState(Guid id, WakeState state, HeldReason? reason = null, DateOnly? heldOn = null);

    void MarkTainted(Guid id);

    /// <summary>
    /// Saves a handled thinking step in one transaction: the step, the count, a Proposed action for each
    /// proposal, and the clearing of the request's body and result.
    /// </summary>
    /// <remarks>Does nothing if the owner deleted something the step's prompt held.</remarks>
    void SaveStep(WakeUp wakeUp, int step, Guid requestId, bool more, IReadOnlyList<BotAction> actions);

    /// <summary>Takes one of the bot's calls for the day, or answers false when none is left.</summary>
    bool TryReserveCall(Guid botId, DateOnly day, int limit, DateTimeOffset at);

    /// <summary>True the first time that day, when the owner is to be told that no call is left.</summary>
    bool TryTellLimit(Guid botId, DateOnly day);

    /// <summary>The bot's calls of the day.</summary>
    CallsToday Calls(Guid botId, DateOnly day);
}
