using System.Globalization;
using Microsoft.Data.Sqlite;

namespace TuttiBot.Infrastructure.Data;

/// <summary>
/// Applies each pending <c>NNNN_name.sql</c> in its own transaction after copying the database (L2-074).
/// </summary>
public sealed class MigrationRunner
{
    private readonly Database database;
    private readonly IReadOnlyList<Migration> migrations;

    public MigrationRunner(Database database)
        : this(database, Embedded())
    {
    }

    public MigrationRunner(Database database, IReadOnlyList<Migration> migrations)
    {
        this.database = database;
        this.migrations = migrations.OrderBy(migration => migration.Version).ToList();
        if (this.migrations.Select(migration => migration.Version).Distinct().Count() != this.migrations.Count)
        {
            throw new InvalidOperationException("Two migrations have the same number.");
        }
    }

    public int LatestVersion => migrations.Count == 0 ? 0 : migrations[^1].Version;

    public int CurrentVersion
    {
        get
        {
            using var connection = database.Open();
            return Version(connection);
        }
    }

    public void Run()
    {
        using var connection = database.Open();
        var current = Version(connection);
        if (current > LatestVersion)
        {
            throw new NewerSchemaException(current, LatestVersion);
        }

        var pending = migrations.Where(migration => migration.Version > current).ToList();
        if (pending.Count == 0)
        {
            return;
        }

        var copy = database.File + ".before-migration";
        if (current > 0)
        {
            using var backup = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = copy, Pooling = false }.ToString());
            backup.Open();
            connection.BackupDatabase(backup);
        }

        foreach (var migration in pending)
        {
            using var transaction = connection.BeginTransaction(deferred: false);
            connection.Execute(migration.Sql + $";\nPRAGMA user_version = {migration.Version.ToString(CultureInfo.InvariantCulture)};");
            transaction.Commit();
        }

        var check = connection.Query("PRAGMA integrity_check", reader => reader.GetString(0));
        if (check is not ["ok"])
        {
            throw new InvalidOperationException($"The database failed its integrity check. A copy is at {copy}.");
        }

        File.Delete(copy);
    }

    private static int Version(SqliteConnection connection) =>
        connection.Query("PRAGMA user_version", reader => reader.GetInt32(0))[0];

    private static List<Migration> Embedded()
    {
        var assembly = typeof(MigrationRunner).Assembly;
        return assembly.GetManifestResourceNames()
            .Where(name => name.StartsWith("Migrations.", StringComparison.Ordinal))
            .Select(name =>
            {
                var file = name["Migrations.".Length..^".sql".Length];
                using var reader = new StreamReader(assembly.GetManifestResourceStream(name)!);
                return new Migration(int.Parse(file.Split('_')[0], CultureInfo.InvariantCulture), file, reader.ReadToEnd());
            })
            .ToList();
    }
}
