using Microsoft.Data.Sqlite;
using TuttiBot.Application.Channels;
using TuttiBot.Application.Settings;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteWhatsAppInboxStore(Database database, ISettingStore settings, TimeProvider clock) : IWhatsAppInboxStore
{
    // The sidecar repeats a message for as long as it runs, which is far less.
    private static readonly TimeSpan Kept = TimeSpan.FromDays(30);

    public int Dropped => int.TryParse(settings.Get(SettingKeys.WhatsAppDropped), out var count) ? count : 0;

    public DateTimeOffset? LastAt => settings.Get(SettingKeys.WhatsAppLastMessage) is { } at ? Database.Time(at) : null;

    public bool Knows(string id) => database.Query(
        "SELECT 1 FROM sent_message_ids WHERE id = $id UNION SELECT 1 FROM received_message_ids WHERE id = $id", row => true, ("$id", id)).Count > 0;

    public bool Reserve(Guid requestId, string digest) => database.Execute(
        "UPDATE approvals SET code = $code WHERE id = $id AND state = 'Pending' AND code IS NULL "
        + "AND NOT EXISTS (SELECT 1 FROM approvals WHERE code = $code)",
        ("$id", requestId), ("$code", digest)) == 1;

    public Guid? Request(string digest) => database.Query(
        "SELECT p.id FROM approvals p JOIN deliveries d ON d.approval_id = p.id "
        + "WHERE p.code = $code AND d.channel = 'WhatsApp' AND d.state IN ('Sending', 'Sent', 'Unclear')",
        row => (Guid?)row.Id(0), ("$code", digest)).SingleOrDefault();

    public void Reply(string id, string text) => database.InTransaction(connection =>
    {
        var now = clock.GetUtcNow();
        if (!TakeOwners(connection, id, now))
        {
            return;
        }

        var notice = Guid.NewGuid();
        connection.Execute(
            "INSERT INTO notices (id, kind, dedupe_key, text, at, ended_at) VALUES ($id, 'decision', $key, $text, $now, $now)",
            ("$id", notice), ("$key", $"decision:{notice:N}"), ("$text", text), ("$now", now));
        SqliteDeliveryStore.Insert(connection, NoticeChannel.WhatsApp, "notice", notice);
    });

    public void Drop(string id) => database.InTransaction(connection =>
    {
        if (Take(connection, id, clock.GetUtcNow()))
        {
            connection.Execute(
                "INSERT INTO settings (key, value) VALUES ($key, '1') ON CONFLICT (key) DO UPDATE SET value = CAST(value AS INTEGER) + 1",
                ("$key", SettingKeys.WhatsAppDropped));
        }
    });

    /// <summary>In the transaction that saves the owner's message. False if it was taken before.</summary>
    internal static bool TakeOwners(SqliteConnection connection, string id, DateTimeOffset now)
    {
        if (!Take(connection, id, now))
        {
            return false;
        }

        connection.Execute(
            "INSERT INTO settings (key, value) VALUES ($key, $now) ON CONFLICT (key) DO UPDATE SET value = $now",
            ("$key", SettingKeys.WhatsAppLastMessage), ("$now", now));
        return true;
    }

    private static bool Take(SqliteConnection connection, string id, DateTimeOffset now)
    {
        connection.Execute("DELETE FROM received_message_ids WHERE received_at < $old", ("$old", now - Kept));
        return connection.Execute(
            "INSERT INTO received_message_ids (id, received_at) VALUES ($id, $now) ON CONFLICT DO NOTHING", ("$id", id), ("$now", now)) == 1;
    }
}
