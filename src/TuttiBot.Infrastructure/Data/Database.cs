using System.Globalization;
using Microsoft.Data.Sqlite;

namespace TuttiBot.Infrastructure.Data;

/// <summary>The one local database (ADR 0018).</summary>
public sealed class Database : IDisposable
{
    private readonly string connectionString;

    public Database(DataFolder folder)
    {
        folder.Create();
        File = System.IO.Path.Combine(folder.Path, "tutti-bot.db");
        connectionString = new SqliteConnectionStringBuilder { DataSource = File, ForeignKeys = true }.ToString();
    }

    public string File { get; }

    public SqliteConnection Open()
    {
        var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA journal_mode = WAL; PRAGMA secure_delete = ON; PRAGMA busy_timeout = 5000;";
        command.ExecuteNonQuery();
        return connection;
    }

    /// <summary>Runs <paramref name="work"/> in one write transaction.</summary>
    public T InTransaction<T>(Func<SqliteConnection, T> work)
    {
        using var connection = Open();
        using var transaction = connection.BeginTransaction(deferred: false);
        var result = work(connection);
        transaction.Commit();
        return result;
    }

    public void InTransaction(Action<SqliteConnection> work) => InTransaction(connection =>
    {
        work(connection);
        return 0;
    });

    public int Execute(string sql, params (string Name, object? Value)[] parameters)
    {
        using var connection = Open();
        return connection.Execute(sql, parameters);
    }

    public List<T> Query<T>(string sql, Func<SqliteDataReader, T> map, params (string Name, object? Value)[] parameters)
    {
        using var connection = Open();
        return connection.Query(sql, map, parameters);
    }

    public static string Text(DateTimeOffset at) => at.UtcDateTime.ToString("O", CultureInfo.InvariantCulture);

    public static DateTimeOffset Time(string text) =>
        DateTimeOffset.Parse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);

    public void Dispose()
    {
        using var connection = new SqliteConnection(connectionString);
        SqliteConnection.ClearPool(connection);
    }
}
