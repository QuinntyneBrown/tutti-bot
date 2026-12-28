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

    /// <summary>A memory that the owner corrected gives way only to later messages of the owner.</summary>
    private const string Replaceable =
        "id = $id AND bot_id = $bot AND (owner_corrected = 0 OR NOT EXISTS (SELECT 1 FROM json_each($sources) s "
        + "LEFT JOIN messages m ON m.id = s.value AND m.sender = 'Owner' AND m.at > memories.updated_at WHERE m.id IS NULL))";

    public IReadOnlyList<QuietConversation> Quiet(DateTimeOffset since) => database.InTransaction(connection => connection
        .Query(
            "SELECT c.id, c.bot_id FROM conversations c WHERE c.meeting_id IS NULL AND c.quiet_since <= $since "
            + "AND EXISTS (SELECT 1 FROM messages m WHERE m.bot_id = c.bot_id AND m.meeting_id IS NULL AND m.extracted = 0) "
            + "AND NOT EXISTS (SELECT 1 FROM extraction_batches b WHERE b.conversation_id = c.id AND b.state IN ('Open', 'Comparing')) "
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

    public void Read(ExtractionBatch batch, IReadOnlyList<ComparedItem> found) => database.InTransaction(connection =>
    {
        if (connection.Execute(
            "UPDATE extraction_batches SET state = 'Comparing', attempts = 1 WHERE id = $id AND state = 'Open'", ("$id", batch.Id)) == 0)
        {
            return;
        }

        foreach (var item in found)
        {
            connection.Execute(
                "INSERT INTO compared_items (batch_id, bot_id, ordinal, type, text, sources) "
                + "VALUES ($batch, $bot, $ordinal, $type, $text, $sources)",
                ("$batch", batch.Id), ("$bot", batch.BotId), ("$ordinal", item.Ordinal), ("$type", item.Type), ("$text", item.Text),
                ("$sources", JsonSerializer.Serialize(item.Sources)));
        }

        connection.Execute($"UPDATE messages SET extracted = 1 WHERE {Covered}", ("$bot", batch.BotId), ("$last", batch.LastMessageId));
        ClearJobs(connection, batch.Id);
        EndIfDecided(connection, batch.Id);
    });

    public IReadOnlyList<ExtractionBatch> ToCompare(DateTimeOffset now) => database.Query(
        BatchColumns + " b WHERE state = 'Comparing' AND (next_try_at IS NULL OR next_try_at <= $now) AND NOT EXISTS ("
        + "SELECT 1 FROM engine_requests r WHERE r.batch_id = b.id AND r.purpose = 'Compare' AND r.handled_at IS NULL) ORDER BY rowid",
        ReadBatch, ("$now", now));

    public List<ComparedItem> Items(Guid batchId) => database.Query(
        "SELECT ordinal, type, text, sources, offered FROM compared_items WHERE batch_id = $batch ORDER BY ordinal",
        r => new ComparedItem(
            r.GetInt32(0), Enum.Parse<MemoryType>(r.GetString(1)), r.GetString(2),
            JsonSerializer.Deserialize<List<Guid>>(r.GetString(3))!, JsonSerializer.Deserialize<List<Guid>>(r.GetString(4))!),
        ("$batch", batchId));

    public void Add(ExtractionBatch batch, IReadOnlyList<(ComparedItem Item, Memory Memory)> added) => database.InTransaction(connection =>
    {
        foreach (var (item, memory) in added.Where(pair => Decide(connection, batch.Id, pair.Item)))
        {
            Insert(connection, memory);
        }

        EndIfDecided(connection, batch.Id);
    });

    public void Offer(IReadOnlyList<ComparedItem> items, EngineRequest request) => database.InTransaction(connection =>
    {
        foreach (var item in items)
        {
            connection.Execute(
                "UPDATE compared_items SET offered = $offered WHERE batch_id = $batch AND ordinal = $ordinal",
                ("$offered", JsonSerializer.Serialize(item.Offered)), ("$batch", request.BatchId), ("$ordinal", item.Ordinal));
        }

        SqliteEngineRequestStore.Insert(connection, request);
    });

    public void Apply(ExtractionBatch batch, IReadOnlyList<(ComparedItem Item, Memory? Memory)> decided) =>
        database.InTransaction(connection =>
        {
            foreach (var (item, memory) in decided.Where(pair => Decide(connection, batch.Id, pair.Item)))
            {
                if (memory is null)
                {
                    continue;
                }

                if (item.Offered.Contains(memory.Id))
                {
                    Replace(connection, memory);
                }
                else
                {
                    Insert(connection, memory);
                }
            }

            ClearJobs(connection, batch.Id);
            EndIfDecided(connection, batch.Id);
        });

    public void CompareLater(ExtractionBatch batch, DateTimeOffset nextTryAt) => database.InTransaction(connection =>
    {
        ClearJobs(connection, batch.Id);
        connection.Execute("UPDATE compared_items SET offered = '[]' WHERE batch_id = $id", ("$id", batch.Id));
        connection.Execute(
            "UPDATE extraction_batches SET attempts = $attempts, next_try_at = $next WHERE id = $id AND state = 'Comparing'",
            ("$id", batch.Id), ("$attempts", batch.Attempts + 1), ("$next", nextTryAt));
    });

    public void Fail(ExtractionBatch batch, DateTimeOffset nextTryAt) => database.InTransaction(connection =>
    {
        if (Close(connection, batch, ExtractionState.Failed, nextTryAt))
        {
            ClearJobs(connection, batch.Id);
        }
    });

    // The prompt and answer hold what a memory says, which the owner may delete later (L2-022).
    private static void ClearJobs(SqliteConnection connection, Guid batchId) =>
        connection.Execute("UPDATE engine_requests SET body = '', result = NULL WHERE batch_id = $id", ("$id", batchId));

    /// <summary>False when the item was decided on before.</summary>
    private static bool Decide(SqliteConnection connection, Guid batchId, ComparedItem item) => connection.Execute(
        "DELETE FROM compared_items WHERE batch_id = $batch AND ordinal = $ordinal", ("$batch", batchId), ("$ordinal", item.Ordinal)) == 1;

    private static void EndIfDecided(SqliteConnection connection, Guid batchId) => connection.Execute(
        "UPDATE extraction_batches SET state = 'Succeeded', next_try_at = NULL WHERE id = $id AND state = 'Comparing' "
        + "AND NOT EXISTS (SELECT 1 FROM compared_items WHERE batch_id = $id)", ("$id", batchId));

    private static void Insert(SqliteConnection connection, Memory memory)
    {
        connection.Execute(
            "INSERT INTO memories (id, bot_id, type, text, vector, model, created_at, updated_at) "
            + "VALUES ($id, $bot, $type, $text, $vector, $model, $updated, $updated)", Values(memory));
        AddSources(connection, memory);
    }

    private static void Replace(SqliteConnection connection, Memory memory)
    {
        connection.Execute(
            "INSERT INTO memory_versions (memory_id, bot_id, text, until) SELECT id, bot_id, text, $updated FROM memories "
            + $"WHERE {Replaceable}", Values(memory));
        if (connection.Execute(
            "UPDATE memories SET type = $type, text = $text, vector = $vector, model = $model, updated_at = $updated, owner_corrected = 0 "
            + $"WHERE {Replaceable}", Values(memory)) == 1)
        {
            // The earlier sources stay: they say the old text, so a deletion must cover them too (L2-022).
            AddSources(connection, memory);
        }
    }

    private static void AddSources(SqliteConnection connection, Memory memory)
    {
        foreach (var source in memory.Sources)
        {
            connection.Execute(
                "INSERT INTO memory_sources (memory_id, bot_id, message_id) VALUES ($id, $bot, $message) ON CONFLICT DO NOTHING",
                ("$id", memory.Id), ("$bot", memory.BotId), ("$message", source));
        }
    }

    private static (string, object?)[] Values(Memory memory) =>
    [
        ("$id", memory.Id), ("$bot", memory.BotId), ("$type", memory.Type), ("$text", memory.Text),
        ("$vector", memory.Vector is { } vector ? MemoryMarshal.AsBytes<float>(vector).ToArray() : null), ("$model", memory.Model),
        ("$updated", memory.UpdatedAt), ("$sources", JsonSerializer.Serialize(memory.Sources)),
    ];

    private static bool Close(SqliteConnection connection, ExtractionBatch batch, ExtractionState state, DateTimeOffset next) =>
        connection.Execute(
            "UPDATE extraction_batches SET state = $state, next_try_at = $next WHERE id = $id AND state = 'Open'",
            ("$id", batch.Id), ("$state", state), ("$next", next)) == 1;

    private static ExtractionBatch ReadBatch(SqliteDataReader r) => new(
        r.Id(0), r.Id(1), r.Id(2), r.Id(3), r.Id(4), Enum.Parse<ExtractionState>(r.GetString(5)), r.GetInt32(6),
        r.TextOrNull(7) is { } next ? Database.Time(next) : null);
}
