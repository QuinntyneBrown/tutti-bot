using TuttiBot.Application.Bots;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Engine;

namespace TuttiBot.Application.Memory;

/// <summary>What the owner does with the memories of one bot.</summary>
public sealed class MemoryService(IMemoryStore memories, RequestSignals signals, ChangeFeed changes)
{
    /// <summary>
    /// Erases the memory for good and leaves its source messages out from now on (L2-022). Jobs in progress that were
    /// given its text are withdrawn, and what they were for is asked anew without it.
    /// </summary>
    /// <returns>False when the bot has no such memory.</returns>
    public bool Delete(BotScope scope, Guid memoryId)
    {
        if (memories.Delete(scope, memoryId) is not { } withdrawn)
        {
            return false;
        }

        foreach (var request in withdrawn)
        {
            signals.Ended(request);
        }

        signals.SendNow();
        changes.Publish("memories", scope.BotId);
        return true;
    }
}
