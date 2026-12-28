using TuttiBot.Domain.Chat;
using TuttiBot.Domain.Engine;
using TuttiBot.Domain.Memories;

namespace TuttiBot.Application.Memory;

public interface IMemoryStore
{
    /// <summary>Bots' own conversations without a message since then that hold messages not yet read, with no batch
    /// running and no answer to the owner still due, which would come second for the day's last call.</summary>
    IReadOnlyList<QuietConversation> Quiet(DateTimeOffset since);

    /// <summary>The messages of the bot's conversation that were not read yet, oldest first.</summary>
    IReadOnlyList<Message> Unread(Guid botId);

    /// <summary>Marks messages as read that hold nothing to learn from.</summary>
    void Skip(Guid botId, IReadOnlyCollection<Guid> messages);

    /// <summary>Saves the batch and its job in one transaction, so neither exists without the other.</summary>
    void Start(ExtractionBatch batch, EngineRequest request);

    ExtractionBatch? Batch(Guid id);

    /// <summary>The messages the batch covers that a memory may cite.</summary>
    IReadOnlySet<Guid> Citable(ExtractionBatch batch);

    /// <summary>The exact texts and amounts that the bot reads from its records instead (L2-016).</summary>
    IReadOnlySet<string> RecordValues(Guid botId);

    /// <summary>
    /// Saves the memories, marks the batch's messages as read and clears its job's texts, in one transaction. Does
    /// nothing if the batch is no longer open.
    /// </summary>
    void Complete(ExtractionBatch batch, IReadOnlyList<Domain.Memories.Memory> memories);

    /// <summary>Leaves the messages unread until the next try and clears the job's texts.</summary>
    void Fail(ExtractionBatch batch, DateTimeOffset nextTryAt);
}
