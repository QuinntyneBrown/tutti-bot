using Microsoft.Data.Sqlite;
using TuttiBot.Application.Engine;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteJobListStore(Database database) : IJobListStore
{
    private const string Finished = "('Succeeded', 'Failed', 'Cancelled', 'Refused')";

    private const string Columns =
        "SELECT job.id, job.bot_id, bots.name, job.purpose, job.state, job.job_status, job.body = '', actions.kind, actions.\"values\", job.first_sent_at, "
        + "job.started_at, job.handled_at, COALESCE(job.run_ms, job.job_ms), job.waiting_message, job.problem "
        + "FROM engine_requests AS job JOIN bots ON bots.id = job.bot_id LEFT JOIN actions ON actions.id = job.action_id WHERE job.withdrawn = 0 AND ";

    public IReadOnlyList<ListedJob> Latest(int ended) => database.QueryReadable(
        "engine_requests",
        Columns + $"(job.state NOT IN {Finished} OR job.rowid IN "
        + $"(SELECT rowid FROM engine_requests WHERE withdrawn = 0 AND state IN {Finished} ORDER BY rowid DESC LIMIT $ended)) ORDER BY job.rowid DESC",
        Read, ("$ended", ended));

    public ListedJob? Find(Guid id) => database.Query(Columns + "job.id = $id", Read, ("$id", id)).SingleOrDefault();

    private static ListedJob Read(SqliteDataReader row)
    {
        var state = Enum.Parse<RequestState>(row.GetString(4));
        return new(
            row.Id(0), row.Id(1), row.GetString(2), Enum.Parse<RequestPurpose>(row.GetString(3)), state, Enum.Parse<JobStatus>(row.GetString(5)),
            state == RequestState.Refused && row.GetBoolean(6), row.TextOrNull(7), row.TextOrNull(8), row.TimeOrNull(9), row.TimeOrNull(10),
            row.TimeOrNull(11), row.LongOrNull(12), row.TextOrNull(13), row.TextOrNull(14));
    }
}
