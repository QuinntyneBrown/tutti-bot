using TuttiBot.Application.Bots;
using TuttiBot.Domain.Memories;

namespace TuttiBot.Application.Memory;

/// <summary>Shows the owner the memories of one bot (L2-021).</summary>
public interface IMemoryReader
{
    /// <summary>The newest first, so that a correction moves none. The last page stands in for one after it.</summary>
    /// <param name="page">From 1.</param>
    MemoryPage Page(BotScope scope, int page);

    /// <summary>Null when the bot has no such memory.</summary>
    KeptMemory? Find(BotScope scope, Guid memoryId);
}
