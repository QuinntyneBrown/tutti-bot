using Microsoft.Data.Sqlite;
using TuttiBot.Application.Bots;
using TuttiBot.Application.Memory;
using TuttiBot.Domain.Memories;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteMemoryReader(Database database) : IMemoryReader
{
    private const string Columns =
        "SELECT k.id, k.type, k.text, k.owner_corrected, k.created_at, k.updated_at, COUNT(m.id), MAX(m.meeting_id IS NOT NULL), "
        + "MIN(m.sender), MIN(m.channel), MAX(m.at) FROM memories k LEFT JOIN memory_sources s ON s.memory_id = k.id "
        + "LEFT JOIN messages m ON m.id = s.message_id WHERE k.bot_id = $bot";

    public MemoryPage Page(BotScope scope, int page) => database.InTransaction(connection =>
    {
        var total = connection.Query("SELECT COUNT(*) FROM memories WHERE bot_id = $bot", row => row.GetInt32(0), ("$bot", scope.BotId))[0];
        var shown = Math.Clamp(page, 1, Math.Max(1, (total + MemoryPage.Size - 1) / MemoryPage.Size));
        return new MemoryPage(
            connection.Query(
                Columns + " GROUP BY k.id ORDER BY k.updated_at DESC, k.rowid DESC LIMIT $size OFFSET $skip", Read,
                ("$bot", scope.BotId), ("$size", MemoryPage.Size), ("$skip", (shown - 1) * MemoryPage.Size)),
            shown, total);
    });

    public KeptMemory? Find(BotScope scope, Guid memoryId) => database.Query(
        Columns + " AND k.id = $id GROUP BY k.id", Read, ("$bot", scope.BotId), ("$id", memoryId)).SingleOrDefault();

    private static KeptMemory Read(SqliteDataReader row) => new(
        row.Id(0), Enum.Parse<MemoryType>(row.GetString(1)), row.GetString(2), Origin(row), row.TimeOrNull(10), row.GetBoolean(3),
        Database.Time(row.GetString(4)), Database.Time(row.GetString(5)));

    private static MemoryOrigin Origin(SqliteDataReader row) => row.GetInt32(6) switch
    {
        0 => MemoryOrigin.Unknown,
        _ when row.GetBoolean(7) => MemoryOrigin.Meeting,
        1 when row.GetString(8) == "Owner" => row.GetString(9) == "WhatsApp" ? MemoryOrigin.WhatsApp : MemoryOrigin.Message,
        _ => MemoryOrigin.Chat,
    };
}
