using Microsoft.Data.Sqlite;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Infrastructure.Tests;

public sealed class MigrationTests : IDisposable
{
    private readonly TempFolder folder = new();

    // Traces to: L2-074
    [Fact]
    public void A_new_folder_gets_the_latest_schema_once()
    {
        using var database = new Database(new DataFolder(folder.Path));
        var runner = new MigrationRunner(database);

        runner.Run();
        runner.Run();

        Assert.Equal(runner.LatestVersion, runner.CurrentVersion);
        Assert.True(runner.LatestVersion >= 1);
        using var connection = database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT count(*) FROM sqlite_master WHERE type = 'table' AND name IN "
            + "('bots','goals','messages','wake_ups','actions','approvals','engine_requests','memories','contacts',"
            + "'meetings','watch_items','action_log','notices','deliveries','sessions','settings')";
        Assert.Equal(16L, command.ExecuteScalar());
        command.CommandText = "PRAGMA journal_mode";
        Assert.Equal("wal", command.ExecuteScalar());
    }

    // Traces to: L2-074
    [Fact]
    public void A_newer_schema_is_refused()
    {
        using var database = new Database(new DataFolder(folder.Path));
        var runner = new MigrationRunner(database);
        runner.Run();
        using (var connection = database.Open())
        {
            using var command = connection.CreateCommand();
            command.CommandText = $"PRAGMA user_version = {runner.LatestVersion + 1}";
            command.ExecuteNonQuery();
        }

        Assert.Throws<NewerSchemaException>(runner.Run);
    }

    // Traces to: L2-074
    [Fact]
    public void A_failed_migration_rolls_back_and_stops_the_start()
    {
        using var database = new Database(new DataFolder(folder.Path));
        var runner = new MigrationRunner(database);
        runner.Run();
        var broken = new MigrationRunner(database, [new Migration(runner.LatestVersion + 1, "next", "CREATE TABLE half (a); nonsense")]);

        Assert.Throws<SqliteException>(broken.Run);
        Assert.Equal(runner.LatestVersion, broken.CurrentVersion);
        using var connection = database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT count(*) FROM sqlite_master WHERE name = 'half'";
        Assert.Equal(0L, command.ExecuteScalar());
    }

    // Traces to: L2-074
    [Fact]
    public void Two_migrations_with_one_number_are_refused()
    {
        using var database = new Database(new DataFolder(folder.Path));

        Assert.Throws<InvalidOperationException>(() => new MigrationRunner(database, [new Migration(1, "a", ""), new Migration(1, "b", "")]));
    }

    // Traces to: L2-073
    [Fact]
    public void Only_one_host_takes_a_data_folder()
    {
        using var first = InstanceLock.TryAcquire(folder.Path);

        Assert.NotNull(first);
        Assert.Null(InstanceLock.TryAcquire(folder.Path));
    }

    public void Dispose() => folder.Dispose();
}
