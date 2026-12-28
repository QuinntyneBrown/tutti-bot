using Microsoft.Data.Sqlite;
using TuttiBot.Application.Chat;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteReplyTimingStore(Database database) : IReplyTimingStore
{
    public IReadOnlyList<ReplyTiming> Latest(int limit) => database.Query(
        "SELECT message_id, bot_id, queued_ms, run_ms, host_ms, total_ms FROM reply_timings ORDER BY rowid DESC LIMIT $limit",
        r => new ReplyTiming(r.Id(0), r.Id(1), r.LongOrNull(2), r.LongOrNull(3), r.GetInt64(4), r.GetInt64(5)),
        ("$limit", limit));

    internal static void Insert(SqliteConnection connection, ReplyTiming timing) => connection.Execute(
        "INSERT INTO reply_timings (message_id, bot_id, queued_ms, run_ms, host_ms, total_ms) "
        + "VALUES ($message, $bot, $queued, $run, $host, $total)",
        ("$message", timing.MessageId), ("$bot", timing.BotId), ("$queued", timing.QueuedMs), ("$run", timing.RunMs),
        ("$host", timing.HostMs), ("$total", timing.TotalMs));
}
