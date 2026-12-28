using TuttiBot.Application.Engine;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteAgentStateStore(Database database) : IAgentStateStore
{
    public AgentPause? Waiting(DateTimeOffset now) => database.Query(
        "SELECT waiting_message, waiting_until FROM engine_requests "
        + "WHERE state = 'Accepted' AND waiting_reason IN ('agent-signed-out', 'agent-limit') "
        + "AND (waiting_until IS NULL OR waiting_until > $now) ORDER BY rowid DESC LIMIT 1",
        row => new AgentPause(true, row.TextOrNull(0), row.TextOrNull(1) is { } until ? Database.Time(until) : null),
        ("$now", now)).SingleOrDefault();

    public (string? Summary, DateTimeOffset At)? FailedInARow(int count)
    {
        // A job whose output only the host refused did run.
        var last = database.Query(
            "SELECT job_status = 'Failed', problem, handled_at FROM engine_requests "
            + "WHERE job_status IN ('Succeeded', 'Failed') AND handled_number IS NOT NULL ORDER BY handled_number DESC LIMIT $count",
            row => (Failed: row.GetBoolean(0), Summary: row.TextOrNull(1), At: Database.Time(row.GetString(2))),
            ("$count", count));
        return last.Count == count && last.All(job => job.Failed) ? (last[0].Summary, last[0].At) : null;
    }
}
