using System.Text.Json;
using Microsoft.Data.Sqlite;
using TuttiBot.Application.Channels;
using TuttiBot.Application.Settings;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Chat;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteDeliveryStore(Database database, TimeProvider clock) : IDeliveryStore
{
    public IReadOnlyList<Delivery> Pending() => database.Query(
        "SELECT d.id, d.channel, coalesce(b.name, 'Tutti Bot'), coalesce(m.text, n.text), p.content, p.expires_at, m.notice, p.id, "
        + "(p.id IS NOT NULL OR (n.id IS NOT NULL AND n.kind <> 'decision') OR (m.notice IS NOT NULL AND m.channel <> 'WhatsApp')) "
        + "FROM deliveries d "
        + "LEFT JOIN messages m ON m.id = d.message_id LEFT JOIN approvals p ON p.id = d.approval_id "
        + "LEFT JOIN notices n ON n.id = d.notice_id LEFT JOIN bots b ON b.id = coalesce(m.bot_id, p.bot_id) WHERE d.state = 'Pending' ORDER BY d.rowid",
        row => new Delivery(
            row.Id(0), Enum.Parse<NoticeChannel>(row.GetString(1)), row.GetString(2), row.TextOrNull(3),
            row.TextOrNull(4) is { } content ? JsonSerializer.Deserialize<ActionContent>(content) : null, row.TimeOrNull(5),
            row.TextOrNull(6) is { } kind ? Enum.Parse<NoticeKind>(kind) : null)
        {
            ApprovalId = row.IsDBNull(7) ? null : row.Id(7),
            CanFallBack = row.GetBoolean(8),
        });

    public bool Claim(Delivery delivery) => database.InTransaction(connection =>
    {
        if (connection.Execute(
            "UPDATE deliveries SET state = 'Sending' WHERE id = $id AND state = 'Pending'", ("$id", delivery.Id)) == 0)
        {
            return false;
        }

        if (delivery.Channel == NoticeChannel.WhatsApp)
        {
            connection.Execute(
                "INSERT INTO sent_message_ids (id, sent_at) VALUES ($id, $now) ON CONFLICT DO NOTHING",
                ("$id", delivery.OutgoingId), ("$now", clock.GetUtcNow()));
        }

        return true;
    });

    public bool UseEmail(Guid id) => database.Execute(
        "UPDATE deliveries SET channel = 'Email' WHERE id = $id AND state = 'Sending' AND channel = 'WhatsApp'", ("$id", id)) == 1;

    public int FailedNotices => database.Query(
        "SELECT count(*) FROM deliveries d LEFT JOIN approvals p ON p.id = d.approval_id "
        + "LEFT JOIN notices n ON n.id = d.notice_id WHERE d.state = 'Failed' "
        + "AND (p.state = 'Pending' OR (n.id IS NOT NULL AND n.ended_at IS NULL))", row => row.GetInt32(0)).Single();

    public void End(Guid id, DeliveryState state) => database.Execute(
        "UPDATE deliveries SET state = $state, sent_at = $sent WHERE id = $id AND state = 'Sending'",
        ("$id", id), ("$state", state), ("$sent", state == DeliveryState.Sent ? clock.GetUtcNow() : null));

    public bool TryAgain(Guid messageId) => database.Execute(
        "UPDATE deliveries SET state = 'Pending' WHERE message_id = $id AND state IN ('Failed', 'Unclear')", ("$id", messageId)) == 1;

    public IReadOnlyDictionary<Guid, MessageDelivery> Of(IReadOnlyList<Guid> messageIds) => database.Query(
        "SELECT message_id, channel, state FROM deliveries WHERE message_id IN (SELECT value FROM json_each($ids))",
        row => (Id: row.Id(0), Delivery: new MessageDelivery(Enum.Parse<NoticeChannel>(row.GetString(1)), Enum.Parse<DeliveryState>(row.GetString(2)))),
        ("$ids", JsonSerializer.Serialize(messageIds))).ToDictionary(row => row.Id, row => row.Delivery);

    public void EndSendingAsUnclear() => database.Execute("UPDATE deliveries SET state = 'Unclear' WHERE state = 'Sending'");

    /// <summary>An answer goes where it was asked, and a notice where the owner chose.</summary>
    internal static void Route(SqliteConnection connection, Message message)
    {
        if (message.Sender != Sender.Owner && message.Channel == MessageChannel.WhatsApp)
        {
            Insert(connection, NoticeChannel.WhatsApp, "message", message.Id);
        }
        else if (message.Notice is not null && Chosen(connection) is { } channel)
        {
            Insert(connection, channel, "message", message.Id);
        }
    }

    internal static void Route(SqliteConnection connection, ApprovalRequest request)
    {
        if (Chosen(connection) is { } channel)
        {
            Insert(connection, channel, "approval", request.Id);
        }
    }

    internal static void RouteNotice(SqliteConnection connection, Guid id)
    {
        if (Chosen(connection) is { } channel)
        {
            Insert(connection, channel, "notice", id);
        }
    }

    internal static void Insert(SqliteConnection connection, NoticeChannel channel, string what, Guid id) => connection.Execute(
        $"INSERT INTO deliveries (id, {what}_id, channel, state, dedupe_key) VALUES ($id, $what, $channel, 'Pending', $key)",
        ("$id", Guid.NewGuid()), ("$what", id), ("$channel", channel), ("$key", $"{what}:{id:N}"));

    /// <summary>Null when the owner wants notices in this app only.</summary>
    private static NoticeChannel? Chosen(SqliteConnection connection) =>
        Enum.TryParse<NoticeChannel>(
            connection.Query("SELECT value FROM settings WHERE key = $key", row => row.GetString(0), ("$key", SettingKeys.Notices)).SingleOrDefault(),
            ignoreCase: true, out var channel) && channel != NoticeChannel.Ui
            ? channel
            : null;
}
