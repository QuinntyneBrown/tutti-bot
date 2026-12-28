using System.Text.Json;
using TuttiBot.Application.Bots;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Memory;
using TuttiBot.Domain;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Engine;
using TuttiBot.Domain.Meetings;
using TuttiBot.Domain.Memories;

namespace TuttiBot.Application.Meetings;

/// <summary>Runs isolated meeting turns, idempotent minutes finalization, and per-participant private memories (L2-025).</summary>
public sealed class MeetingService(
    IMeetingStore store,
    IBotStore bots,
    IMemoryReader memoryReader,
    CallBudget calls,
    JobFactory jobs,
    IEngineRequestStore requests,
    RequestSignals signals,
    ChangeFeed changes,
    TimeProvider clock)
{
    public Meeting Start(string title, IReadOnlyList<Guid> botIds)
    {
        var distinct = botIds.Distinct().ToArray();
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("title", "Enter a title for the meeting.");
        }

        if (distinct.Length < 2)
        {
            throw new DomainException("botIds", "Choose at least two bots for a meeting.");
        }

        foreach (var botId in distinct)
        {
            if (bots.Find(botId) is null)
            {
                throw new DomainException("botIds", "Choose existing bots.");
            }
        }

        var participants = distinct.Select((id, position) => new MeetingParticipant(id, position)).ToArray();
        var meeting = new Meeting(Guid.NewGuid(), title.Trim(), MeetingState.Open, clock.GetUtcNow(), null, false, null, participants);
        store.Create(meeting);
        changes.Publish("meetings");
        return meeting;
    }

    /// <summary>Adds an owner message and queues isolated turn requests for each participant in order.</summary>
    public Meeting SendOwnerMessage(Guid meetingId, string text)
    {
        var meeting = store.Find(meetingId) ?? throw new DomainException("meeting", "Meeting not found.");
        if (meeting.State != MeetingState.Open)
        {
            throw new DomainException("meeting", "This meeting is no longer open.");
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new DomainException("text", "Enter a message.");
        }

        var now = clock.GetUtcNow();
        store.AddMessage(new MeetingMessage(Guid.NewGuid(), meetingId, null, "Owner", text.Trim(), now));

        foreach (var participant in meeting.Participants.OrderBy(p => p.Position))
        {
            var bot = bots.Find(participant.BotId);
            if (bot is null)
            {
                Skip(meetingId, participant.BotId, "Bot was deleted.", now);
                continue;
            }

            if (bot.Status == BotStatus.Paused)
            {
                Skip(meetingId, participant.BotId, $"{bot.Name} is paused.", now);
                continue;
            }

            if (!calls.TryReserve(participant.BotId))
            {
                Skip(meetingId, participant.BotId, $"{bot.Name} reached its daily limit.", now);
                continue;
            }

            store.SetSkipReason(meetingId, participant.BotId, null);
            var prompt = BuildTurnPrompt(meeting, bot);
            var request = jobs.Draft(new JobSpec(bot.Id, RequestPurpose.Think, prompt)
            {
                BatchId = meetingId,
                ConversationId = meetingId,
                Urgent = true,
            });
            requests.Add(request);
            signals.SendNow();
        }

        changes.Publish("meetings");
        return store.Find(meetingId)!;
    }

    /// <summary>Builds a turn prompt containing only this bot's private data and the shared meeting transcript.</summary>
    public string BuildTurnPrompt(Meeting meeting, Bot bot)
    {
        var transcript = store.Transcript(meeting.Id);
        var privateMemories = memoryReader.Page(new BotScope(bot.Id), 1).Items
            .Select(item => $"- {item.Text}");
        var lines = transcript.Select(m => $"{m.Sender}: {m.Text}");
        return $"You are {bot.Name} in the meeting \"{meeting.Title}\".\n"
            + $"Your purpose: {bot.Purpose}\n"
            + $"Your private memories:\n{string.Join('\n', privateMemories)}\n\n"
            + $"Transcript:\n{string.Join('\n', lines)}";
    }

    public Meeting End(Guid meetingId)
    {
        var meeting = store.Find(meetingId) ?? throw new DomainException("meeting", "Meeting not found.");
        if (meeting.State == MeetingState.Done)
        {
            return meeting;
        }

        var now = clock.GetUtcNow();
        var transcript = store.Transcript(meetingId);
        var untrusted = transcript.Any(m => m.Untrusted);
        store.SetState(meetingId, MeetingState.Processing, endedAt: meeting.EndedAt ?? now, untrusted: untrusted, minutesError: null);

        var lines = transcript.Select(m => $"{m.Sender}: {m.Text}").ToList();
        var parts = TranscriptSplitter.Split(lines, MinutesPrompt.Budget);
        if (parts.Count == 0)
        {
            parts = ["(No messages were recorded in this meeting.)"];
        }

        var existingParts = store.Parts(meetingId).ToDictionary(p => p.Number);
        for (var i = 0; i < parts.Count; i++)
        {
            var number = i + 1;
            if (!existingParts.ContainsKey(number))
            {
                store.SavePart(new MeetingPart(meetingId, number, "Pending", parts[i]));
            }
        }

        var names = ParticipantNames(meeting);
        var billingBot = meeting.Participants.OrderBy(p => p.Position)
            .Select(p => bots.Find(p.BotId))
            .FirstOrDefault(b => b is { Status: BotStatus.Active });

        if (billingBot is not null && store.FindMinutes(meetingId) is null)
        {
            var prompt = parts.Count == 1
                ? MinutesPrompt.WritePart(meeting, names, 1, 1, parts[0])
                : MinutesPrompt.WritePart(meeting, names, 1, parts.Count, parts[0]);
            var request = jobs.Draft(new JobSpec(billingBot.Id, RequestPurpose.Minutes, prompt)
            {
                Schema = MinutesSchema.Json,
                BatchId = meetingId,
                ConversationId = meetingId,
            });
            requests.Add(request);
            signals.SendNow();
        }

        changes.Publish("meetings");
        return store.Find(meetingId)!;
    }

    /// <summary>Finalizes a meeting synchronously from summary text (used by the minutes handler and recovery).</summary>
    public void CompleteMinutes(Guid meetingId, string summaryText)
    {
        var meeting = store.Find(meetingId);
        if (meeting is null || meeting.State == MeetingState.Done)
        {
            return;
        }

        var names = ParticipantNames(meeting);
        var text = $"Participants: {string.Join(", ", names)}\nDate: {meeting.StartedAt:yyyy-MM-dd}\n\n{summaryText}";
        store.SaveMinutes(new Minutes(meetingId, text, DateOnly.FromDateTime(meeting.StartedAt.UtcDateTime), meeting.Untrusted));
        ExtractParticipantMemories(meeting);
        store.SetState(meetingId, MeetingState.Done, minutesError: null);
        changes.Publish("meetings");
    }

    /// <summary>Records a minutes failure while keeping the input unprocessed so it can be retried (L2-060 AC4).</summary>
    public void ReportMinutesFailure(Guid meetingId, string reason)
    {
        var meeting = store.Find(meetingId);
        if (meeting is null)
        {
            return;
        }

        store.SetState(meetingId, MeetingState.Processing, minutesError: reason);
        changes.Publish("meetings");
    }

    public void ExtractParticipantMemories(Meeting meeting)
    {
        var parts = store.Parts(meeting.Id);
        if (parts.Count == 0)
        {
            return;
        }

        var now = clock.GetUtcNow();
        foreach (var participant in meeting.Participants.OrderBy(p => p.Position))
        {
            if (bots.Find(participant.BotId) is null)
            {
                continue;
            }

            foreach (var part in parts.OrderBy(p => p.Number))
            {
                if (store.ParticipantPartState(meeting.Id, participant.BotId, part.Number) == "Done")
                {
                    continue;
                }

                var memoryText = $"Meeting \"{meeting.Title}\" (part {part.Number}): {Truncate(part.Text ?? "", 400)}";
                store.SaveParticipantMemory(participant.BotId, memoryText, now);
                store.SetParticipantPartState(meeting.Id, participant.BotId, part.Number, "Done");
            }
        }
    }

    public IReadOnlyList<string> ParticipantNames(Meeting meeting) =>
        [.. meeting.Participants.OrderBy(p => p.Position).Select(p => bots.Find(p.BotId)?.Name ?? "Deleted bot")];

    private void Skip(Guid meetingId, Guid botId, string reason, DateTimeOffset now)
    {
        store.SetSkipReason(meetingId, botId, reason);
        store.AddMessage(new MeetingMessage(Guid.NewGuid(), meetingId, botId, "Host", $"Skipped: {reason}", now));
    }

    private static string Truncate(string value, int max) =>
        value.Length <= max ? value : value[..max];
}
