using Microsoft.Data.Sqlite;
using TuttiBot.Application.Changes;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteSeenFileStore(Database database) : ISeenFileStore
{
    public IReadOnlySet<string> Paths(Guid botId) => database.Query(
        "SELECT path FROM seen_files WHERE bot_id = $bot", row => row.GetString(0), ("$bot", botId)).ToHashSet(StringComparer.Ordinal);

    internal static void Insert(SqliteConnection connection, Guid botId, IReadOnlyList<FoundFile> files)
    {
        foreach (var file in files)
        {
            connection.Execute(
                "INSERT OR IGNORE INTO seen_files (bot_id, path, size, modified_at) VALUES ($bot, $path, $size, $at)",
                ("$bot", botId), ("$path", file.Path), ("$size", file.Size), ("$at", file.ModifiedAt));
        }
    }
}
