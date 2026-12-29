using TuttiBot.Application.Bots;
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
    /// Saves what the job found, marks the batch's messages as read and clears the job's texts, in one transaction.
    /// Does nothing if the batch is no longer open.
    /// </summary>
    void Read(ExtractionBatch batch, IReadOnlyList<ComparedItem> found);

    /// <summary>Leaves the messages unread until the next try and clears the job's texts.</summary>
    void Fail(ExtractionBatch batch, DateTimeOffset nextTryAt);

    /// <summary>Batches with items to compare, due and with no comparison job running.</summary>
    IReadOnlyList<ExtractionBatch> ToCompare(DateTimeOffset now);

    List<ComparedItem> Items(Guid batchId);

    /// <summary>Saves items as new memories and ends the batch when none is left.</summary>
    void Add(ExtractionBatch batch, IReadOnlyList<(ComparedItem Item, Domain.Memories.Memory Memory)> added);

    /// <summary>Saves what the job may choose from together with the job.</summary>
    void Offer(IReadOnlyList<ComparedItem> items, EngineRequest request);

    /// <summary>
    /// Saves each decision, a null for none, in one transaction and only while its item still waits. A memory that the
    /// owner corrected gives way only to what the owner wrote later. A replaced text is kept as an earlier version.
    /// </summary>
    void Apply(ExtractionBatch batch, IReadOnlyList<(ComparedItem Item, Domain.Memories.Memory? Memory)> decided);

    void CompareLater(ExtractionBatch batch, DateTimeOffset nextTryAt);

    /// <summary>Saves the owner's text with its vector, if there is one, and keeps the old text as an earlier version.</summary>
    void Correct(BotScope scope, Guid memoryId, string text, float[]? vector, string? model, DateTimeOffset now);

    /// <summary>Memories saved without a vector while the embedding model was unavailable (L2-064).</summary>
    IReadOnlyList<UnindexedMemory> Unindexed(int limit = 100);

    /// <summary>Writes the embedding vector for a memory saved while the model was unavailable.</summary>
    void SetVector(Guid memoryId, Guid botId, float[] vector, string model);

    /// <summary>Count of memories missing a vector plus messages not yet extracted.</summary>
    int PendingIndexingCount();

    /// <summary>
    /// Erases the memory with its vector and earlier texts, suppresses its source messages, and withdraws the requests
    /// in progress whose prompt holds any of it, in one transaction.
    /// </summary>
    /// <returns>The withdrawn requests, or null when the bot has no such memory.</returns>
    IReadOnlyList<Guid>? Delete(BotScope scope, Guid memoryId);
}
