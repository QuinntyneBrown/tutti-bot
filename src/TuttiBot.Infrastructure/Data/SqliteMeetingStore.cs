using Microsoft.Data.Sqlite;
using TuttiBot.Application.Meetings;
using TuttiBot.Domain.Meetings;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteMeetingStore(Database database) : IMeetingStore
{
    public void Create(Meeting meeting) => database.InTransaction(connection =>
    {
        connection.Execute(
            "INSERT INTO meetings (id, title, state, started_at, ended_at, untrusted, minutes_error) "
            + "VALUES ($id, $title, $state, $started, $ended, $untrusted, $error)",
            ("$id", meeting.Id), ("$title", meeting.Title), ("$state", meeting.State),
            ("$started", meeting.StartedAt), ("$ended", meeting.EndedAt),
            ("$untrusted", meeting.Untrusted), ("$error", meeting.MinutesError));

        foreach (var participant in meeting.Participants)
        {
            connection.Execute(
                "INSERT INTO meeting_participants (meeting_id, bot_id, position, skip_reason) "
                + "VALUES ($meeting, $bot, $pos, $skip)",
                ("$meeting", meeting.Id), ("$bot", participant.BotId),
                ("$pos", participant.Position), ("$skip", participant.SkipReason));
            connection.Execute(
                "INSERT INTO conversations (id, bot_id, meeting_id, quiet_since) "
                + "VALUES ($id, $bot, $meeting, $at)",
                ("$id", Guid.NewGuid()), ("$bot", participant.BotId),
                ("$meeting", meeting.Id), ("$at", meeting.StartedAt));
        }
    });

    public Meeting? Find(Guid id)
    {
        var row = database.Query(
            "SELECT id, title, state, started_at, ended_at, untrusted, minutes_error FROM meetings WHERE id = $id",
            ReadMeeting, ("$id", id)).SingleOrDefault();
        if (row is null)
        {
            return null;
        }

        var participants = database.Query(
            "SELECT bot_id, position, skip_reason FROM meeting_participants WHERE meeting_id = $id ORDER BY position",
            r => new MeetingParticipant(r.GetGuid(0), r.GetInt32(1), r.IsDBNull(2) ? null : r.GetString(2)),
            ("$id", id));
        return row with { Participants = participants };
    }

    public IReadOnlyList<Meeting> List()
    {
        var meetings = database.Query(
            "SELECT id, title, state, started_at, ended_at, untrusted, minutes_error FROM meetings ORDER BY started_at DESC",
            ReadMeeting);
        return [.. meetings.Select(m => m with
        {
            Participants = database.Query(
                "SELECT bot_id, position, skip_reason FROM meeting_participants WHERE meeting_id = $id ORDER BY position",
                r => new MeetingParticipant(r.GetGuid(0), r.GetInt32(1), r.IsDBNull(2) ? null : r.GetString(2)),
                ("$id", m.Id)),
        })];
    }

    public void AddMessage(MeetingMessage message) => database.InTransaction(connection =>
    {
        var conversationId = connection.Query(
            "SELECT id FROM conversations WHERE meeting_id = $meeting LIMIT 1",
            r => r.GetString(0),
            ("$meeting", message.MeetingId)).FirstOrDefault();
        if (conversationId is null)
        {
            conversationId = Guid.NewGuid().ToString();
            var botId = message.BotId ?? Guid.Empty;
            connection.Execute(
                "INSERT INTO conversations (id, bot_id, meeting_id, quiet_since) VALUES ($id, $bot, $meeting, $at)",
                ("$id", conversationId), ("$bot", botId), ("$meeting", message.MeetingId), ("$at", message.At));
        }

        connection.Execute(
            "INSERT INTO messages (id, conversation_id, bot_id, meeting_id, sender, channel, text, at, untrusted, too_long, notice) "
            + "VALUES ($id, $conv, $bot, $meeting, $sender, 'App', $text, $at, $untrusted, 0, 'Plain')",
            ("$id", message.Id), ("$conv", conversationId), ("$bot", message.BotId), ("$meeting", message.MeetingId),
            ("$sender", message.Sender), ("$text", message.Text), ("$at", message.At), ("$untrusted", message.Untrusted));
    });

    public IReadOnlyList<MeetingMessage> Transcript(Guid meetingId) => database.Query(
        "SELECT id, meeting_id, bot_id, sender, text, at, untrusted FROM messages WHERE meeting_id = $id ORDER BY rowid",
        r => new MeetingMessage(
            r.GetGuid(0),
            r.GetGuid(1),
            r.IsDBNull(2) ? null : r.GetGuid(2),
            r.GetString(3),
            r.GetString(4),
            DateTimeOffset.Parse(r.GetString(5)),
            r.GetInt32(6) != 0),
        ("$id", meetingId));

    public void SetState(Guid meetingId, MeetingState state, DateTimeOffset? endedAt = null, bool? untrusted = null, string? minutesError = null) =>
        database.Execute(
            "UPDATE meetings SET state = $state, ended_at = COALESCE($ended, ended_at), "
            + "untrusted = COALESCE($untrusted, untrusted), minutes_error = $error WHERE id = $id",
            ("$id", meetingId), ("$state", state), ("$ended", endedAt),
            ("$untrusted", untrusted), ("$error", minutesError));

    public void SetSkipReason(Guid meetingId, Guid botId, string? reason) =>
        database.Execute(
            "UPDATE meeting_participants SET skip_reason = $reason WHERE meeting_id = $meeting AND bot_id = $bot",
            ("$meeting", meetingId), ("$bot", botId), ("$reason", reason));

    public void SavePart(MeetingPart part) =>
        database.Execute(
            "INSERT INTO meeting_parts (meeting_id, number, state, text) VALUES ($meeting, $num, $state, $text) "
            + "ON CONFLICT (meeting_id, number) DO UPDATE SET state = $state, text = $text",
            ("$meeting", part.MeetingId), ("$num", part.Number), ("$state", part.State), ("$text", part.Text));

    public IReadOnlyList<MeetingPart> Parts(Guid meetingId) => database.Query(
        "SELECT meeting_id, number, state, text FROM meeting_parts WHERE meeting_id = $id ORDER BY number",
        r => new MeetingPart(r.GetGuid(0), r.GetInt32(1), r.GetString(2), r.IsDBNull(3) ? null : r.GetString(3)),
        ("$id", meetingId));

    public void SaveMinutes(Minutes minutes) =>
        database.Execute(
            "INSERT OR IGNORE INTO minutes (meeting_id, text, date, untrusted) VALUES ($meeting, $text, $date, $untrusted)",
            ("$meeting", minutes.MeetingId), ("$text", minutes.Text),
            ("$date", minutes.Date.ToString("yyyy-MM-dd")), ("$untrusted", minutes.Untrusted));

    public Minutes? FindMinutes(Guid meetingId) => database.Query(
        "SELECT meeting_id, text, date, untrusted FROM minutes WHERE meeting_id = $id",
        r => new Minutes(r.GetGuid(0), r.GetString(1), DateOnly.Parse(r.GetString(2)), r.GetInt32(3) != 0),
        ("$id", meetingId)).SingleOrDefault();

    public IReadOnlyList<Minutes> AllMinutes() => database.Query(
        "SELECT meeting_id, text, date, untrusted FROM minutes ORDER BY date DESC",
        r => new Minutes(r.GetGuid(0), r.GetString(1), DateOnly.Parse(r.GetString(2)), r.GetInt32(3) != 0));

    public void SetParticipantPartState(Guid meetingId, Guid botId, int partNumber, string state) =>
        database.Execute(
            "INSERT INTO meeting_participant_parts (meeting_id, bot_id, part_number, state) "
            + "VALUES ($meeting, $bot, $part, $state) "
            + "ON CONFLICT (meeting_id, bot_id, part_number) DO UPDATE SET state = $state",
            ("$meeting", meetingId), ("$bot", botId), ("$part", partNumber), ("$state", state));

    public string? ParticipantPartState(Guid meetingId, Guid botId, int partNumber) => database.Query(
        "SELECT state FROM meeting_participant_parts WHERE meeting_id = $meeting AND bot_id = $bot AND part_number = $part",
        r => r.GetString(0),
        ("$meeting", meetingId), ("$bot", botId), ("$part", partNumber)).SingleOrDefault();

    public void SaveParticipantMemory(Guid botId, string text, DateTimeOffset at) =>
        database.Execute(
            "INSERT INTO memories (id, bot_id, type, text, owner_corrected, created_at, updated_at) "
            + "VALUES ($id, $bot, 'Fact', $text, 0, $at, $at)",
            ("$id", Guid.NewGuid()), ("$bot", botId), ("$text", text), ("$at", at));

    private static Meeting ReadMeeting(SqliteDataReader r) => new(
        r.GetGuid(0),
        r.GetString(1),
        Enum.Parse<MeetingState>(r.GetString(2)),
        DateTimeOffset.Parse(r.GetString(3)),
        r.IsDBNull(4) ? null : DateTimeOffset.Parse(r.GetString(4)),
        r.GetInt32(5) != 0,
        r.IsDBNull(6) ? null : r.GetString(6),
        []);
}
