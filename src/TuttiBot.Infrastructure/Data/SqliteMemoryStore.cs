using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using TuttiBot.Application.Memory;
using TuttiBot.Domain.Chat;
using TuttiBot.Domain.Engine;
using TuttiBot.Domain.Memories;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteMemoryStore(Database database) : IMemoryStore
{
    private const string BatchColumns =
        "SELECT id, bot_id, conversation_id, first_message_id, last_message_id, state, attempts, next_try_at FROM extraction_batches";

    /// <summary>The messages a batch covers that are not read yet; one that it skipped is among them.</summary>
    private const string Covered =
        "bot_id = $bot AND meeting_id IS NULL AND extracted = 0 AND rowid <= (SELECT rowid FROM messages WHERE id = $last)";

    public IReadOnlyList<QuietConversation> Quiet(DateTimeOffset since) => database.InTransaction(connection => connection
        .Query(
            "SELECT c.id, c.bot_id FROM conversations c WHERE c.meeting_id IS NULL AND c.quiet_since <= $since "
            + "AND EXISTS (SELECT 1 FROM messages m WHERE m.bot_id = c.bot_id AND m.meeting_id IS NULL AND m.extracted = 0) "
            + "AND NOT EXISTS (SELECT 1 FROM extraction_batches b WHERE b.conversation_id = c.id AND b.state = 'Open') "
            + "AND NOT EXISTS (SELECT 1 FROM wake_ups w WHERE w.bot_id = c.bot_id AND w.origin = 'Message' "
            + "AND w.state IN ('Pending', 'Handling', 'Held')) ORDER BY c.rowid",
            r => (Id: r.Id(0), Bot: r.Id(1)), ("$since", since))
        .ConvertAll(quiet => new QuietConversation(quiet.Id, quiet.Bot, connection.Query(
            BatchColumns + " WHERE conversation_id = $id ORDER BY rowid DESC LIMIT 1", ReadBatch, ("$id", quiet.Id)).SingleOrDefault())));

    public IReadOnlyList<Message> Unread(Guid botId) => database.Query(
        SqliteChatStore.Columns + " WHERE bot_id = $bot AND meeting_id IS NULL AND extracted = 0 ORDER BY rowid", SqliteChatStore.Read,
        ("$bot", botId));

    public void Skip(Guid botId, IReadOnlyCollection<Guid> messages) => database.Execute(
        "UPDATE messages SET extracted = 1 WHERE bot_id = $bot AND id IN (SELECT value FROM json_each($ids))",
        ("$bot", botId), ("$ids", JsonSerializer.Serialize(messages)));

    public void Start(ExtractionBatch batch, EngineRequest request) => database.InTransaction(connection =>
    {
        connection.Execute(
            "INSERT INTO extraction_batches (id, bot_id, conversation_id, first_message_id, last_message_id, state, attempts) "
            + "VALUES ($id, $bot, $conversation, $first, $last, $state, $attempts)",
            ("$id", batch.Id), ("$bot", batch.BotId), ("$conversation", batch.ConversationId), ("$first", batch.FirstMessageId),
            ("$last", batch.LastMessageId), ("$state", batch.State), ("$attempts", batch.Attempts));
        SqliteEngineRequestStore.Insert(connection, request);
    });

    public ExtractionBatch? Batch(Guid id) =>
        database.Query(BatchColumns + " WHERE id = $id", ReadBatch, ("$id", id)).SingleOrDefault();

    public IReadOnlySet<Guid> Citable(ExtractionBatch batch) => database.Query(
        $"SELECT id FROM messages WHERE {Covered} AND untrusted = 0 AND sender <> 'Host'", r => r.Id(0),
        ("$bot", batch.BotId), ("$last", batch.LastMessageId)).ToHashSet();

    public IReadOnlySet<string> RecordValues(Guid botId) => database.Query(
        "SELECT title FROM goals WHERE bot_id = $bot UNION SELECT description FROM goals WHERE bot_id = $bot "
        + "UNION SELECT name FROM contacts UNION SELECT notes FROM contacts "
        + "UNION SELECT description FROM watch_items WHERE bot_id = $bot "
        + "UNION SELECT amount || ' ' || currency FROM price_readings WHERE bot_id = $bot",
        r => r.GetString(0), ("$bot", botId)).ToHashSet(StringComparer.OrdinalIgnoreCase);

    public void Complete(ExtractionBatch batch, IReadOnlyList<Memory> memories) => database.InTransaction(connection =>
    {
        if (!Close(connection, batch, ExtractionState.Succeeded, null))
        {
            return;
        }

        foreach (var memory in memories)
        {
            connection.Execute(
                "INSERT INTO memories (id, bot_id, type, text, vector, model, created_at, updated_at) "
                + "VALUES ($id, $bot, $type, $text, $vector, $model, $created, $updated)",
                ("$id", memory.Id), ("$bot", memory.BotId), ("$type", memory.Type), ("$text", memory.Text),
                ("$vector", memory.Vector is { } vector ? MemoryMarshal.AsBytes<float>(vector).ToArray() : null), ("$model", memory.Model),
                ("$created", memory.CreatedAt), ("$updated", memory.UpdatedAt));
            foreach (var source in memory.Sources)
            {
                connection.Execute(
                    "INSERT INTO memory_sources (memory_id, bot_id, message_id) VALUES ($id, $bot, $message)",
                    ("$id", memory.Id), ("$bot", memory.BotId), ("$message", source));
            }
        }

        connection.Execute($"UPDATE messages SET extracted = 1 WHERE {Covered}", ("$bot", batch.BotId), ("$last", batch.LastMessageId));
        ClearJob(connection, batch);
    });

    public void Fail(ExtractionBatch batch, DateTimeOffset nextTryAt) => database.InTransaction(connection =>
    {
        if (Close(connection, batch, ExtractionState.Failed, nextTryAt))
        {
            ClearJob(connection, batch);
        }
    });

    // The prompt and answer hold what a memory says, which the owner may delete later (L2-022).
    private static void ClearJob(SqliteConnection connection, ExtractionBatch batch) =>
        connection.Execute("UPDATE engine_requests SET body = '', result = NULL WHERE batch_id = $id", ("$id", batch.Id));

    private static bool Close(SqliteConnection connection, ExtractionBatch batch, ExtractionState state, DateTimeOffset? next) =>
        connection.Execute(
            "UPDATE extraction_batches SET state = $state, next_try_at = $next WHERE id = $id AND state = 'Open'",
            ("$id", batch.Id), ("$state", state), ("$next", next)) == 1;

    private static ExtractionBatch ReadBatch(SqliteDataReader r) => new(
        r.Id(0), r.Id(1), r.Id(2), r.Id(3), r.Id(4), Enum.Parse<ExtractionState>(r.GetString(5)), r.GetInt32(6),
        r.TextOrNull(7) is { } next ? Database.Time(next) : null);
}
