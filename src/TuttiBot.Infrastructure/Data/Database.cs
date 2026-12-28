using System.Collections.Concurrent;
using System.Globalization;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace TuttiBot.Infrastructure.Data;

/// <summary>The one local database (ADR 0018).</summary>
public sealed partial class Database : IDisposable
{
    private readonly string connectionString;
    private readonly ILogger logger;
    private readonly ConcurrentDictionary<string, bool> unreadable = new();

    public Database(DataFolder folder, ILogger<Database>? logger = null)
    {
        this.logger = logger ?? NullLogger<Database>.Instance;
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

    /// <summary>
    /// Like <see cref="Query"/>, for work that must go on: a row that cannot be read is logged once and left out. Its
    /// first column is the ID.
    /// </summary>
    public List<T> QueryReadable<T>(
        string table, string sql, Func<SqliteDataReader, T> map, params (string Name, object? Value)[] parameters)
        where T : class =>
        [.. Query(
            sql,
            row =>
            {
                try
                {
                    return map(row);
                }
                catch (Exception damaged) when (damaged is FormatException or ArgumentException or InvalidCastException or JsonException)
                {
                    var id = row.GetValue(0).ToString()!;
                    if (unreadable.TryAdd($"{table} {id}", true))
                    {
                        LogUnreadable(logger, table, id, damaged.GetType().Name);
                    }

                    return null;
                }
            },
            parameters).OfType<T>()];

    public static string Text(DateTimeOffset at) => at.UtcDateTime.ToString("O", CultureInfo.InvariantCulture);

    public static DateTimeOffset Time(string text) =>
        DateTimeOffset.Parse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);

    public void Dispose()
    {
        using var connection = new SqliteConnection(connectionString);
        SqliteConnection.ClearPool(connection);
    }

    // Without the exception, whose text can quote the value.
    [LoggerMessage(1, LogLevel.Error, "A saved row of {Table} could not be read and is left out: {Id} ({Reason})")]
    private static partial void LogUnreadable(ILogger logger, string table, string id, string reason);
}
