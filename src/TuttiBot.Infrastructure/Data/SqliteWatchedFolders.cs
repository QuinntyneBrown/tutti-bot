using Microsoft.Data.Sqlite;
using TuttiBot.Application.Changes;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteWatchedFolders(Database database) : IWatchedFolders
{
    public IReadOnlyList<string> Of(Guid botId) =>
        database.Query("SELECT path FROM watched_folders WHERE bot_id = $bot ORDER BY path", r => r.GetString(0), ("$bot", botId));

    public void Replace(Guid botId, IReadOnlyList<string> paths)
    {
        var before = paths.Except(Of(botId)).SelectMany(Files).ToList();
        database.InTransaction(connection =>
        {
            Save(connection, botId, paths);
            SqliteSeenFileStore.Insert(connection, botId, before);
            foreach (var path in connection.Query("SELECT path FROM seen_files WHERE bot_id = $bot", row => row.GetString(0), ("$bot", botId))
                .Where(path => !paths.Any(folder => RealPath.IsInside(folder, path))))
            {
                connection.Execute("DELETE FROM seen_files WHERE bot_id = $bot AND path = $path", ("$bot", botId), ("$path", path));
            }
        });
    }

    public IEnumerable<FoundFile> Files(string folder) => FolderFiles.In(folder);

    private static void Save(SqliteConnection connection, Guid botId, IReadOnlyList<string> paths)
    {
        connection.Execute("DELETE FROM watched_folders WHERE bot_id = $bot", ("$bot", botId));
        foreach (var path in paths)
        {
            connection.Execute("INSERT INTO watched_folders (bot_id, path) VALUES ($bot, $path)", ("$bot", botId), ("$path", path));
        }
    }

    public string? RealFolder(string path) => RealPath.Of(path) is { } real && Directory.Exists(real) ? real : null;

    public bool TouchesData(string realFolder) => RealPath.Of(Path.GetDirectoryName(database.File)!) is not { } data
        || RealPath.IsInside(realFolder, data) || RealPath.IsInside(data, realFolder) || !RealPath.IsOther(realFolder, data);

    public string? Resolve(Guid botId, string path) =>
        RealPath.Of(path) is { } real && File.Exists(real)
        && Of(botId).Select(RealPath.Of).Any(folder => folder is not null && RealPath.IsInside(folder, real))
            ? real
            : null;
}
