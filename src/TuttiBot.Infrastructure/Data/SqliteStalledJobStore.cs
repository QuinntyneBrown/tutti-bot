using Microsoft.Data.Sqlite;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Engine;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteStalledJobStore(Database database) : IStalledJobStore
{
    public IReadOnlyList<StalledJob> Stalled(Guid botId, DateTimeOffset silentSince, DateTimeOffset queuedSince) => database.Query(
        "SELECT job.id, job.purpose, actions.kind, actions.\"values\", job.job_status, job.waiting_message FROM engine_requests AS job "
        + "LEFT JOIN actions ON actions.id = job.action_id WHERE job.bot_id = $bot AND job.state = 'Accepted' AND job.withdrawn = 0 "
        + "AND job.stall_reported_at IS NULL AND (job.job_status = 'Queued' AND job.status_at <= $queued "
        + "OR job.job_status = 'Running' AND max(job.status_at, coalesce(job.last_output_at, '')) <= $silent) ORDER BY job.rowid",
        Read, ("$bot", botId), ("$silent", silentSince), ("$queued", queuedSince));

    internal static void Report(SqliteConnection connection, IEnumerable<Guid> requests, DateTimeOffset at)
    {
        foreach (var id in requests)
        {
            connection.Execute("UPDATE engine_requests SET stall_reported_at = $at WHERE id = $id", ("$id", id), ("$at", at));
        }
    }

    private static StalledJob Read(SqliteDataReader row)
    {
        var (purpose, status) = (Enum.Parse<RequestPurpose>(row.GetString(1)), Enum.Parse<JobStatus>(row.GetString(4)));
        return new(
            row.Id(0), JobTitle.Of(purpose, row.TextOrNull(2), row.TextOrNull(3)), !row.IsDBNull(2), status,
            status == JobStatus.Queued ? row.TextOrNull(5) : null);
    }
}
