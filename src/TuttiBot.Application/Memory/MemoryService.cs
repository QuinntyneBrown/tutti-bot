using TuttiBot.Application.Bots;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Engine;
using TuttiBot.Domain;
using TuttiBot.Domain.Memories;

namespace TuttiBot.Application.Memory;

/// <summary>What the owner does with the memories of one bot.</summary>
public sealed class MemoryService(
    IMemoryStore memories, IMemoryReader reader, IEmbeddingModel model, RequestSignals signals, ChangeFeed changes, TimeProvider clock)
{
    /// <summary>Puts the owner's words in place of the bot's. Only what the owner says later replaces them.</summary>
    /// <returns>Null when the bot has no such memory.</returns>
    public KeptMemory? Correct(BotScope scope, Guid memoryId, string? text)
    {
        if (reader.Find(scope, memoryId) is null)
        {
            return null;
        }

        var said = text?.Trim() ?? "";
        if (said.Length == 0)
        {
            throw new DomainException("text", "A memory can’t be empty. To remove it, delete it instead.");
        }

        if (said.Length > Domain.Memories.Memory.TextLength)
        {
            throw new DomainException("text", $"Use at most {Domain.Memories.Memory.TextLength} characters.");
        }

        // Without the model it has no vector, and is found again once it was indexed (L2-064).
        var vector = model.Available ? model.Embed(said) : null;
        memories.Correct(scope, memoryId, said, vector, vector is null ? null : model.Name, clock.GetUtcNow());
        changes.Publish("memories", scope.BotId);
        return reader.Find(scope, memoryId);
    }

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
