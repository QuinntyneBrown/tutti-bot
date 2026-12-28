using TuttiBot.Application.Bots;
using TuttiBot.Application.Changes;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteBotEraser(Database database, ChangeFeed changes, TimeProvider clock) : IBotEraser
{
    private static readonly string[] PrivateTables =
    [
        "memory_versions",
        "compared_items",
        "memory_sources",
        "memories",
        "suppressed_messages",
        "extraction_batches",
        "reply_timings",
        "outside_attempts",
        "approvals",
        "actions",
        "wake_steps",
        "wake_ups",
        "research_results",
        "research_runs",
        "research_times",
        "seen_files",
        "watched_folders",
        "goal_notes",
        "goals",
        "price_readings",
        "watch_items",
        "policy_overrides",
        "call_counts",
        "check_markers",
        "follow_up_bots",
        "engine_requests",
        "messages",
        "conversations",
    ];

    public bool Erase(Guid botId)
    {
        var deleted = database.InTransaction(connection =>
        {
            if (connection.Query("SELECT id FROM bots WHERE id = $id", r => r.GetGuid(0), ("$id", botId)).Count == 0)
            {
                return false;
            }

            var now = clock.GetUtcNow();

            // Decline open approvals and unfinished actions first (fires log_ended_action trigger).
            connection.Execute(
                "UPDATE approvals SET state = 'Declined', answered_at = $now WHERE bot_id = $id AND state = 'Pending'",
                ("$id", botId), ("$now", now));
            connection.Execute(
                "UPDATE actions SET state = 'Declined', ended_at = $now WHERE bot_id = $id AND state IN ('Proposed', 'Waiting')",
                ("$id", botId), ("$now", now));

            // Keep action_log entries with kind, times, policy result and outcome, but redact content and reason.
            connection.Execute(
                "UPDATE action_log SET content = '[redacted]', reason = '[redacted]', detail = NULL WHERE bot_id = $id",
                ("$id", botId));

            // Delete bot-owned private rows in dependency order, skipping any table renamed by a migration.
            var existing = connection.Query(
                "SELECT name FROM sqlite_master WHERE type = 'table'",
                r => r.GetString(0)).ToHashSet(StringComparer.Ordinal);
            foreach (var table in PrivateTables)
            {
                if (existing.Contains(table))
                {
                    connection.Execute($"DELETE FROM {table} WHERE bot_id = $id", ("$id", botId));
                }
            }

            connection.Execute("DELETE FROM bots WHERE id = $id", ("$id", botId));
            return true;
        });

        if (deleted)
        {
            changes.Publish("bots");
            changes.Publish("work");
        }

        return deleted;
    }
}
