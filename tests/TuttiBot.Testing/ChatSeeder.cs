using TuttiBot.Infrastructure.Data;

namespace TuttiBot.Testing;

/// <summary>Fills a bot's chat with synthetic messages "message 1" to "message n", alternating owner and bot.</summary>
public static class ChatSeeder
{
    public static void Fill(Database database, Guid botId, int count) => database.InTransaction(connection =>
    {
        connection.Execute(
            "INSERT INTO conversations (id, bot_id, quiet_since) VALUES ($id, $bot, '2026-01-01T00:00:00Z') ON CONFLICT DO NOTHING",
            ("$id", Guid.NewGuid()), ("$bot", botId));
        connection.Execute(
            "WITH RECURSIVE n(i) AS (SELECT 1 UNION ALL SELECT i + 1 FROM n WHERE i < $count) "
            + "INSERT INTO messages (id, conversation_id, bot_id, sender, channel, text, at) "
            + "SELECT printf('%08x-0000-4000-8000-%012x', abs(random()) % 4294967296, i), c.id, $bot, "
            + "CASE i % 2 WHEN 0 THEN 'Bot' ELSE 'Owner' END, 'Ui', 'message ' || i, "
            + "strftime('%Y-%m-%dT%H:%M:%fZ', '2026-01-01', '+' || i || ' minutes') "
            + "FROM n, conversations c WHERE c.bot_id = $bot AND c.meeting_id IS NULL ORDER BY i",
            ("$bot", botId), ("$count", count));
    });
}
