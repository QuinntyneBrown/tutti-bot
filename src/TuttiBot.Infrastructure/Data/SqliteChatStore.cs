using System.Text.Json;
using Microsoft.Data.Sqlite;
using TuttiBot.Application.Bots;
using TuttiBot.Application.Chat;
using TuttiBot.Domain.Chat;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteChatStore(Database database) : IChatStore
{
    internal const string Columns = "SELECT id, bot_id, sender, channel, text, at, untrusted, too_long, progress, notice FROM messages";

    public bool Add(Message message, WakeUp? wakeUp = null, string? receivedAs = null) => database.InTransaction(connection =>
    {
        if (receivedAs is not null && !SqliteWhatsAppInboxStore.TakeOwners(connection, receivedAs, message.At))
        {
            return false;
        }

        Insert(connection, message, actionId: null);
        if (wakeUp is not null)
        {
            SqliteWakeStore.Insert(connection, wakeUp);
        }

        return true;
    });

    public IReadOnlyList<Message> Page(BotScope scope, Guid? before, int limit)
    {
        var page = database.Query(
            Columns + " WHERE bot_id = $bot AND meeting_id IS NULL"
            + " AND ($before IS NULL OR rowid < (SELECT rowid FROM messages WHERE id = $before AND bot_id = $bot))"
            + " ORDER BY rowid DESC LIMIT $limit",
            Read, ("$bot", scope.BotId), ("$before", before), ("$limit", limit));
        page.Reverse();
        return page;
    }

    public IReadOnlyList<Message> ForPrompt(BotScope scope, int count)
    {
        var newest = database.Query(
            Columns + " WHERE bot_id = $bot AND meeting_id IS NULL AND id NOT IN (SELECT message_id FROM suppressed_messages WHERE bot_id = $bot)"
            + " ORDER BY rowid DESC LIMIT $count",
            Read, ("$bot", scope.BotId), ("$count", count));
        newest.Reverse();
        return newest;
    }

    public Message? LatestNews() => database.Query(
        Columns + " WHERE (sender = 'Bot' OR notice <> 'Plain') AND meeting_id IS NULL ORDER BY rowid DESC LIMIT 1", Read).SingleOrDefault();

    public MessageChannel? ChannelOf(Guid id) => database.Query(
        "SELECT channel FROM messages WHERE id = $id", row => (MessageChannel?)Enum.Parse<MessageChannel>(row.GetString(0)), ("$id", id)).SingleOrDefault();

    public Message? Find(BotScope scope, Guid id) => database.Query(
        Columns + " WHERE id = $id AND bot_id = $bot", Read, ("$id", id), ("$bot", scope.BotId)).SingleOrDefault();

    /// <summary>Saves a message in its bot's conversation, once for each action.</summary>
    internal static void Insert(SqliteConnection connection, Message message, Guid? actionId)
    {
        connection.Execute(
            "INSERT INTO conversations (id, bot_id, quiet_since) VALUES ($id, $bot, $at) "
            + "ON CONFLICT (bot_id) WHERE meeting_id IS NULL DO UPDATE SET quiet_since = $at",
            ("$id", Guid.NewGuid()), ("$bot", message.BotId), ("$at", message.At));
        var added = connection.Execute(
            "INSERT INTO messages (id, conversation_id, bot_id, sender, channel, text, at, untrusted, too_long, action_id, progress, notice) "
            + "SELECT $id, id, $bot, $sender, $channel, $text, $at, $untrusted, $long, $action, $progress, $notice "
            + "FROM conversations WHERE bot_id = $bot AND meeting_id IS NULL "
            + "ON CONFLICT (action_id) DO NOTHING",
            ("$id", message.Id), ("$bot", message.BotId), ("$sender", message.Sender), ("$channel", message.Channel),
            ("$text", message.Text), ("$at", message.At), ("$untrusted", message.Untrusted), ("$long", message.TooLong),
            ("$action", actionId), ("$progress", message.Progress is { } progress ? JsonSerializer.Serialize(progress) : null),
            ("$notice", message.Notice));
        if (added == 1)
        {
            SqliteDeliveryStore.Route(connection, message);
        }
    }

    internal static Message Read(SqliteDataReader r) => new(
        r.Id(0), r.Id(1), Enum.Parse<Sender>(r.GetString(2)), Enum.Parse<MessageChannel>(r.GetString(3)), r.GetString(4),
        Database.Time(r.GetString(5)), r.GetBoolean(6), r.GetBoolean(7))
    {
        Progress = r.TextOrNull(8) is { } progress ? JsonSerializer.Deserialize<Progress>(progress) : null,
        Notice = r.TextOrNull(9) is { } notice ? Enum.Parse<NoticeKind>(notice) : null,
    };
}
