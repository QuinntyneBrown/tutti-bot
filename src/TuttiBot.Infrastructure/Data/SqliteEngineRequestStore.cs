using Microsoft.Data.Sqlite;
using TuttiBot.Application.Engine;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteEngineRequestStore(Database database, TimeProvider clock) : IEngineRequestStore
{
    internal const string Columns =
        "SELECT id, bot_id, purpose, body, key, state, wake_up_id, step, attempt, job_id, first_sent_at, next_try_at, "
        + "send_failures, job_status, job_attempt, waiting_message, result, action_id, conversation_id, batch_id, "
        + "retry_of, queued_ms, run_ms, job_ms, started_at, handled_at, problem, last_event_id, last_output_at, waiting_reason, rebuild, withdrawn, waiting_until FROM engine_requests";

    public void Add(EngineRequest request) => database.InTransaction(connection => Insert(connection, request));

    internal static void Insert(SqliteConnection connection, EngineRequest request) => connection.Execute(
        "INSERT INTO engine_requests (id, bot_id, purpose, body, key, state, wake_up_id, step, attempt, job_status, "
        + "action_id, conversation_id, batch_id, retry_of, rebuild) "
        + "VALUES ($id, $bot, $purpose, $body, $key, $state, $wake, $step, $attempt, $status, $action, $conversation, $batch, $retryOf, $rebuild)",
        ("$id", request.Id), ("$bot", request.BotId), ("$purpose", request.Purpose), ("$body", request.Body),
        ("$key", request.Key), ("$state", request.State), ("$wake", request.WakeUpId), ("$step", request.Step),
        ("$attempt", request.Attempt), ("$status", request.JobStatus),
        ("$action", request.ActionId), ("$conversation", request.ConversationId), ("$batch", request.BatchId),
        ("$retryOf", request.RetryOf), ("$rebuild", request.Rebuild));

    public EngineRequest? Find(Guid id) => database.Query(Columns + " WHERE id = $id", Read, ("$id", id)).SingleOrDefault();

    public EngineRequest? FindStep(Guid wakeUpId, int step) => database.Query(
        Columns + " WHERE wake_up_id = $wake AND step = $step ORDER BY attempt DESC, rebuild DESC LIMIT 1", Read,
        ("$wake", wakeUpId), ("$step", step)).SingleOrDefault();

    public IReadOnlyList<EngineRequest> Thinking(Guid wakeUpId) => database.Query(
        Columns + " WHERE wake_up_id = $wake AND purpose = 'Think' ORDER BY rowid", Read, ("$wake", wakeUpId));

    public EngineRequest? FindForAction(Guid actionId) => database.Query(
        Columns + " WHERE action_id = $action ORDER BY attempt DESC LIMIT 1", Read, ("$action", actionId)).SingleOrDefault();

    public IReadOnlyList<EngineRequest> DueToSend(DateTimeOffset now) => database.QueryReadable(
        "engine_requests",
        Columns + " WHERE state IN ('Saved', 'Sending', 'Unknown') AND withdrawn = 0 AND (next_try_at IS NULL OR next_try_at <= $now) ORDER BY rowid",
        Read, ("$now", now));

    public IReadOnlyList<EngineRequest> Withdrawn() => database.QueryReadable(
        "engine_requests",
        Columns + " WHERE withdrawn = 1 AND state IN ('Saved', 'Sending', 'Unknown', 'Accepted') ORDER BY rowid", Read);

    public IReadOnlyList<EngineRequest> Accepted() => database.QueryReadable("engine_requests", Columns + " WHERE state = 'Accepted' ORDER BY rowid", Read);

    public void Save(EngineRequest request) => database.Execute(
        "UPDATE engine_requests SET status_at = CASE WHEN $job IS NOT NULL AND (job_id IS NULL OR job_status <> $status OR job_attempt <> $jobAttempt) "
        + "THEN $now ELSE status_at END, state = $state, body = CASE WHEN withdrawn THEN '' ELSE $body END, job_id = $job, first_sent_at = $first, next_try_at = $next, "
        + "send_failures = $failures, job_status = $status, job_attempt = $jobAttempt, waiting_message = $waiting, "
        + "result = CASE WHEN withdrawn THEN NULL ELSE $result END, queued_ms = $queued, run_ms = $run, job_ms = $total, started_at = $started, problem = $problem, "
        + "last_event_id = $event, last_output_at = $output, waiting_reason = $reason, waiting_until = $until WHERE id = $id",
        ("$id", request.Id), ("$state", request.State), ("$body", request.Body), ("$job", request.JobId), ("$first", request.FirstSentAt),
        ("$next", request.NextTryAt), ("$failures", request.SendFailures), ("$status", request.JobStatus),
        ("$jobAttempt", request.JobAttempt), ("$waiting", request.WaitingMessage), ("$result", request.Result),
        ("$queued", request.QueuedMs), ("$run", request.RunMs), ("$total", request.JobMs),
        ("$started", request.StartedAt), ("$problem", request.Problem),
        ("$event", request.LastEventId), ("$output", request.LastOutputAt), ("$reason", request.WaitingReason), ("$until", request.WaitingUntil),
        ("$now", clock.GetUtcNow()));

    public IReadOnlyList<EngineRequest> Unhandled() => database.QueryReadable(
        "engine_requests",
        Columns + " WHERE state IN ('Succeeded', 'Failed', 'Cancelled', 'Refused') AND handled_at IS NULL ORDER BY rowid", Read);

    // Without a handled number: what comes of the retry is what the bot hears of.
    public void Replace(EngineRequest ended, EngineRequest retry) => database.InTransaction(connection =>
    {
        if (connection.Execute(
                "UPDATE engine_requests SET handled_at = $now WHERE id = $id AND handled_at IS NULL",
                ("$id", ended.Id), ("$now", clock.GetUtcNow())) == 1)
        {
            Insert(connection, retry);
        }
    });

    public void MarkHandled(Guid id, DateTimeOffset at) => database.Execute(
        "UPDATE engine_requests SET handled_at = $at, "
        + "handled_number = (SELECT COALESCE(MAX(handled_number), 0) + 1 FROM engine_requests) WHERE id = $id AND handled_at IS NULL", ("$id", id), ("$at", at));

    internal static EngineRequest Read(SqliteDataReader r) => new(
        r.Id(0), r.Id(1), Enum.Parse<RequestPurpose>(r.GetString(2)), r.GetString(3), r.GetString(4),
        Enum.Parse<RequestState>(r.GetString(5)), r.IdOrNull(6), r.IsDBNull(7) ? null : r.GetInt32(7),
        r.GetInt32(8), r.IdOrNull(9),
        r.TextOrNull(10) is { } first ? Database.Time(first) : null,
        r.TextOrNull(11) is { } next ? Database.Time(next) : null,
        r.GetInt32(12), Enum.Parse<JobStatus>(r.GetString(13)), r.GetInt32(14), r.TextOrNull(15), r.TextOrNull(16))
    {
        ActionId = r.IdOrNull(17),
        ConversationId = r.IdOrNull(18),
        BatchId = r.IdOrNull(19),
        RetryOf = r.IdOrNull(20),
        QueuedMs = r.LongOrNull(21),
        RunMs = r.LongOrNull(22),
        JobMs = r.LongOrNull(23),
        StartedAt = r.TextOrNull(24) is { } started ? Database.Time(started) : null,
        HandledAt = r.TextOrNull(25) is { } handled ? Database.Time(handled) : null,
        Problem = r.TextOrNull(26),
        LastEventId = r.TextOrNull(27),
        LastOutputAt = r.TextOrNull(28) is { } output ? Database.Time(output) : null,
        WaitingReason = r.TextOrNull(29),
        Rebuild = r.GetInt32(30),
        Withdrawn = r.GetBoolean(31),
        WaitingUntil = r.TextOrNull(32) is { } until ? Database.Time(until) : null,
    };
}
