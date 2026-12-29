using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Data.Sqlite;
using TuttiBot.Application.Bots;
using TuttiBot.Application.Memory;
using TuttiBot.Application.Think;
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

        DropSuppressed(connection, batch.BotId);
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
        EndIfDecided(connection, batch.Id);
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

    public void Correct(BotScope scope, Guid memoryId, string text, float[]? vector, string? model, DateTimeOffset now) =>
        database.InTransaction(connection =>
        {
            (string, object?)[] values =
            [
                ("$id", memoryId), ("$bot", scope.BotId), ("$text", text), ("$vector", Bytes(vector)), ("$model", model), ("$now", now),
            ];
            connection.Execute(
                "INSERT INTO memory_versions (memory_id, bot_id, text, until) SELECT id, bot_id, text, $now FROM memories "
                + "WHERE id = $id AND bot_id = $bot", values);
            connection.Execute(
                "UPDATE memories SET text = $text, vector = $vector, model = $model, updated_at = $now, owner_corrected = 1, untrusted = 0 "
                + "WHERE id = $id AND bot_id = $bot", values);
        });

    public IReadOnlyList<UnindexedMemory> Unindexed(int limit = 100) => database.Query(
        "SELECT id, bot_id, text FROM memories WHERE vector IS NULL ORDER BY rowid LIMIT $limit",
        r => new UnindexedMemory(r.Id(0), r.Id(1), r.GetString(2)),
        ("$limit", limit));

    public void SetVector(Guid memoryId, Guid botId, float[] vector, string model) => database.Execute(
        "UPDATE memories SET vector = $vector, model = $model WHERE id = $id AND bot_id = $bot AND vector IS NULL",
        ("$id", memoryId), ("$bot", botId), ("$vector", Bytes(vector)), ("$model", model));

    public int PendingIndexingCount() =>
        database.Query("SELECT COUNT(*) FROM memories WHERE vector IS NULL", r => r.GetInt32(0))[0]
        + database.Query("SELECT COUNT(*) FROM messages WHERE meeting_id IS NULL AND extracted = 0", r => r.GetInt32(0))[0];

    public IReadOnlyList<Guid>? Delete(BotScope scope, Guid memoryId)
    {
        var withdrawn = database.InTransaction(connection =>
        {
            (string, object?)[] named = [("$id", memoryId), ("$bot", scope.BotId)];
            var held = connection.Query(
                "SELECT text FROM memories WHERE id = $id AND bot_id = $bot "
                + "UNION SELECT text FROM memory_versions WHERE memory_id = $id AND bot_id = $bot "
                + "UNION SELECT m.text FROM memory_sources s JOIN messages m ON m.id = s.message_id WHERE s.memory_id = $id AND s.bot_id = $bot",
                r => r.GetString(0), named);
            if (held.Count == 0)
            {
                return null;
            }

            connection.Execute(
                "INSERT INTO suppressed_messages (bot_id, message_id) SELECT bot_id, message_id FROM memory_sources "
                + "WHERE memory_id = $id AND bot_id = $bot ON CONFLICT DO NOTHING", named);
            connection.Execute("DELETE FROM memories WHERE id = $id AND bot_id = $bot", named);
            connection.Execute(
                "UPDATE messages SET extracted = 1 WHERE bot_id = $bot AND id IN (SELECT message_id FROM suppressed_messages WHERE bot_id = $bot)", named);
            DropSuppressed(connection, scope.BotId);
            return Withdraw(connection, scope.BotId, held.ConvertAll(DataBlock.Filter));
        });
        if (withdrawn is not null)
        {
            // The text is overwritten in the database file, and the log still has it until it is emptied.
            database.Query("PRAGMA wal_checkpoint(TRUNCATE)", r => r.GetInt32(0));
        }

        return withdrawn;
    }

    /// <summary>Withdraws what has not been used yet and was given one of these texts.</summary>
    private static List<Guid> Withdraw(SqliteConnection connection, Guid botId, List<string> held)
    {
        var holding = connection.Query(
            "SELECT r.id, r.body FROM engine_requests r LEFT JOIN wake_ups w ON w.id = r.wake_up_id "
            + "WHERE r.bot_id = $bot AND r.withdrawn = 0 AND r.body <> '' AND ((r.purpose IN ('Extract', 'Compare') AND r.handled_at IS NULL) "
            + "OR (r.purpose = 'Think' AND w.state <> 'Done' AND r.step > w.step_count))",
            r => (Id: r.Id(0), Prompt: JsonNode.Parse(r.GetString(1))!["prompt"]!.GetValue<string>()), ("$bot", botId))
            .Where(request => held.Exists(text => request.Prompt.Contains(text, StringComparison.Ordinal)))
            .Select(request => request.Id).ToList();
        holding.ForEach(id => connection.Execute(
            "UPDATE engine_requests SET withdrawn = 1, body = '', result = NULL WHERE id = $id", ("$id", id)));
        return holding;
    }

    /// <summary>Forgets what a running extraction or comparison found in a message that is left out since.</summary>
    private static void DropSuppressed(SqliteConnection connection, Guid botId) => connection.Execute(
        "DELETE FROM compared_items WHERE bot_id = $bot AND EXISTS (SELECT 1 FROM json_each(sources) s "
        + "JOIN suppressed_messages m ON m.message_id = s.value AND m.bot_id = $bot)", ("$bot", botId));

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
        if (connection.Query("SELECT 1 FROM memories WHERE id = $id AND bot_id = $bot", r => 1, ("$id", memory.Id), ("$bot", memory.BotId)).Count == 0)
        {
            // The owner deleted the old memory since; what is new stands on its own.
            Insert(connection, memory with { Id = Guid.NewGuid() });
            return;
        }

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

    private static byte[]? Bytes(float[]? vector) => vector is null ? null : MemoryMarshal.AsBytes<float>(vector).ToArray();

    private static (string, object?)[] Values(Memory memory) =>
    [
        ("$id", memory.Id), ("$bot", memory.BotId), ("$type", memory.Type), ("$text", memory.Text),
        ("$vector", Bytes(memory.Vector)), ("$model", memory.Model),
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
