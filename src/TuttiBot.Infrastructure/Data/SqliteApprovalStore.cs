using System.Text.Json;
using Microsoft.Data.Sqlite;
using TuttiBot.Application.Actions;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteApprovalStore(Database database, TimeProvider clock) : IApprovalStore
{
    private const string Columns =
        "SELECT p.id, p.bot_id, p.action_id, a.reason, p.content, p.state, p.expires_at, a.tainted "
        + "FROM approvals p JOIN actions a ON a.id = p.action_id";

    public ApprovalRequest? Find(Guid id) => database.Query(Columns + " WHERE p.id = $id", Read, ("$id", id)).SingleOrDefault();

    public ApprovalRequest? PendingFor(Guid actionId) => database.Query(
        Columns + " WHERE p.action_id = $action AND p.state = 'Pending'", Read, ("$action", actionId)).SingleOrDefault();

    public IReadOnlyList<ApprovalRequest> Pending() =>
        database.QueryReadable("approvals", Columns + " WHERE p.state = 'Pending' ORDER BY p.rowid DESC", Read);

    public IReadOnlyList<ApprovalRequest> Expired(DateTimeOffset since) => database.Query(
        Columns + " WHERE p.state = 'Expired' AND p.expires_at >= $since ORDER BY p.expires_at DESC", Read, ("$since", since));

    public ActionContent? Approved(Guid actionId) => database.Query(
        Columns + " WHERE p.action_id = $action AND p.state = 'Approved'", Read, ("$action", actionId)).SingleOrDefault()?.Content;

    public IReadOnlyList<BotAction> ApprovedAndRunning() => database.QueryReadable(
        "actions",
        SqliteActionStore.Columns + " WHERE state = 'Running' AND id IN (SELECT action_id FROM approvals WHERE state = 'Approved') "
        + "ORDER BY rowid", SqliteActionStore.Read);

    public void Ask(ApprovalRequest request) => database.InTransaction(connection =>
    {
        if (connection.Execute(
            "UPDATE actions SET state = 'Waiting' WHERE id = $id AND state = 'Proposed'", ("$id", request.ActionId)) == 1)
        {
            Insert(connection, request);
        }
    });

    public bool Approve(ApprovalRequest request) => Close(request, ApprovalState.Approved, ActionState.Running);

    public bool Close(ApprovalRequest request, ApprovalState state, ActionState action) =>
        BotAction.Allows(ActionState.Waiting, action) && database.InTransaction(connection =>
            connection.Execute(
                "UPDATE approvals SET state = $state WHERE id = $id AND state = 'Pending' "
                + "AND EXISTS (SELECT 1 FROM actions WHERE id = action_id AND state = 'Waiting')",
                ("$id", request.Id), ("$state", state)) == 1
            && connection.Execute(
                "UPDATE actions SET state = $state WHERE id = $id AND state = 'Waiting'",
                ("$id", request.ActionId), ("$state", action)) == 1);

    public void Supersede(ApprovalRequest old, ApprovalRequest fresh) => database.InTransaction(connection =>
    {
        if (connection.Execute(
            "UPDATE approvals SET state = 'Superseded' WHERE id = $id AND state = 'Pending'", ("$id", old.Id)) == 1)
        {
            Insert(connection, fresh);
        }
    });

    public void AskAnew(BotAction old, BotAction again, ApprovalRequest fresh) => database.InTransaction(connection =>
    {
        if (connection.Execute(
            "UPDATE actions SET state = 'Failed', ended_at = $at WHERE id = $id AND state = 'Running'",
            ("$id", old.Id), ("$at", clock.GetUtcNow())) == 1)
        {
            connection.Execute(
                "UPDATE approvals SET state = 'Superseded' WHERE action_id = $id AND state = 'Approved'", ("$id", old.Id));
            var place = connection.Query(
                "SELECT MAX(ordinal) + 1 FROM actions WHERE wake_up_id = $wake AND step = $step", r => r.GetInt32(0),
                ("$wake", old.WakeUpId), ("$step", old.Step)).Single();
            SqliteActionStore.Insert(connection, again with { Ordinal = place });
            Insert(connection, fresh);
        }
    });

    private static void Insert(SqliteConnection connection, ApprovalRequest request) => connection.Execute(
        "INSERT INTO approvals (id, bot_id, action_id, digest, content, state, expires_at) "
        + "VALUES ($id, $bot, $action, $digest, $content, $state, $expires)",
        ("$id", request.Id), ("$bot", request.BotId), ("$action", request.ActionId), ("$digest", request.Digest),
        ("$content", JsonSerializer.Serialize(request.Content)), ("$state", request.State), ("$expires", request.ExpiresAt));

    private static ApprovalRequest Read(SqliteDataReader r) => new(
        r.Id(0), r.Id(1), r.Id(2), r.GetString(3), JsonSerializer.Deserialize<ActionContent>(r.GetString(4))!,
        Enum.Parse<ApprovalState>(r.GetString(5)), Database.Time(r.GetString(6)), r.GetBoolean(7));
}
