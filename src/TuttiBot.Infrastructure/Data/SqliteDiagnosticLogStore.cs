using TuttiBot.Application.Diagnostics;
using TuttiBot.Application.Think;
using TuttiBot.Domain.Diagnostics;

namespace TuttiBot.Infrastructure.Data;

/// <summary>Stores redacted diagnostic log entries with 14-day retention separate from action_log (L2-075).</summary>
public sealed class SqliteDiagnosticLogStore(Database database, SecretGuard guard, TimeProvider clock) : IDiagnosticLogStore
{
    public void Record(string level, string message, Guid? botId = null, Guid? wakeUpId = null, Guid? actionId = null, Guid? jobId = null, DateTimeOffset? at = null)
    {
        var safeMessage = guard.Holds(message) ? "[redacted]" : message;
        var timestamp = at ?? clock.GetUtcNow();
        database.Execute(
            "INSERT INTO diagnostic_logs (at, level, message, bot_id, wake_up_id, action_id, job_id) "
            + "VALUES ($at, $level, $message, $bot, $wake, $action, $job)",
            ("$at", timestamp), ("$level", level), ("$message", safeMessage),
            ("$bot", botId), ("$wake", wakeUpId), ("$action", actionId), ("$job", jobId));
    }

    public IReadOnlyList<DiagnosticLogEntry> Latest(int count = 100) => database.Query(
        "SELECT id, at, level, message, bot_id, wake_up_id, action_id, job_id "
        + "FROM diagnostic_logs ORDER BY id DESC LIMIT $limit",
        r => new DiagnosticLogEntry(
            r.GetInt64(0),
            DateTimeOffset.Parse(r.GetString(1)),
            r.GetString(2),
            r.GetString(3),
            r.IsDBNull(4) ? null : r.GetGuid(4),
            r.IsDBNull(5) ? null : r.GetGuid(5),
            r.IsDBNull(6) ? null : r.GetGuid(6),
            r.IsDBNull(7) ? null : r.GetGuid(7)),
        ("$limit", Math.Clamp(count, 1, 500)));

    public int PruneOlderThan(DateTimeOffset cutoff) =>
        database.Execute("DELETE FROM diagnostic_logs WHERE at < $cutoff", ("$cutoff", cutoff));
}
