using TuttiBot.Application.Actions;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Engine;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Chat;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Chat;

/// <summary>Answers a progress question in the bot's chat from saved jobs and actions, with no model call (L2-014).</summary>
public sealed class ProgressReport(
    IProgressStore work, IEngineRequestStore requests, IChatStore chats, EngineStatus engine, ChangeFeed changes, TimeProvider clock)
{
    private const int Limit = 20;
    private const int DetailLength = 200;
    private static readonly TimeSpan Recent = TimeSpan.FromHours(24);

    public Message Answer(Guid botId, MessageChannel channel)
    {
        var now = clock.GetUtcNow();
        var stopped = engine.State == EngineState.Unreachable;
        // How long a job runs is known only up to the last time Tutti was read.
        var readAt = stopped ? engine.ReadAt : null;
        var actions = work.Actions(botId, now - Recent, Limit);
        var items = actions.Select(action => Item(action, readAt ?? now))
            .Concat(work.Jobs(botId, now - Recent, Limit).Select(job => new ProgressItem(TitleOf(job.Purpose), StateOf(job), Detail(job, readAt ?? now))))
            .OrderBy(item => item.State)
            .Take(Limit)
            .ToList();
        var progress = new Progress(items, stopped, readAt);
        var message = new Message(
            Guid.NewGuid(), botId, Sender.Host, channel, Text(progress), now, Untrusted: actions.Any(action => action.Tainted))
        {
            Progress = progress,
        };
        chats.Add(message);
        changes.Publish("messages", botId);
        return message;
    }

    private static string TitleOf(RequestPurpose purpose) => purpose switch
    {
        RequestPurpose.Think => "Think about what to do next",
        RequestPurpose.Extract => "Find what to remember in the chat",
        RequestPurpose.Compare => "Compare new memories with earlier ones",
        RequestPurpose.Minutes => "Write the minutes of a meeting",
        RequestPurpose.Research => "Research",
        RequestPurpose.Photo => "Edit photos",
        _ => "Run a general job",
    };

    private static ProgressState StateOf(EngineRequest job) => job switch
    {
        { Ended: true } => ProgressState.Failed,
        { JobStatus: JobStatus.Running } => ProgressState.Running,
        _ => ProgressState.Queued,
    };

    private static string Short(string text) => text.Length <= DetailLength ? text : text[..(DetailLength - 1)] + "…";

    private static string Length(TimeSpan time) => time switch
    {
        { TotalMinutes: < 1 } => "less than a minute",
        { TotalHours: < 1 } => $"{(int)time.TotalMinutes} min",
        _ => $"{(int)time.TotalHours} h {time.Minutes} min",
    };

    private ProgressItem Item(BotAction action, DateTimeOffset readAt)
    {
        var title = ActionTitle.Of(action.Kind, action.Values);
        if (action.State == ActionState.Waiting)
        {
            return new(title, ProgressState.Waiting, "Waiting for your approval");
        }

        if (action.State == ActionState.Running)
        {
            return requests.FindForAction(action.Id) is { Ended: false } job
                ? new(title, StateOf(job), Detail(job, readAt))
                : new(title, ProgressState.Running, "Running on this computer");
        }

        return action.State == ActionState.Done
            ? new(title, ProgressState.Done, $"Done {At(action.EndedAt)}")
            : new(title, ProgressState.Failed, $"Failed {At(action.EndedAt)}");
    }

    private string Detail(EngineRequest job, DateTimeOffset readAt) => StateOf(job) switch
    {
        ProgressState.Failed => $"Failed {At(job.HandledAt)}",
        ProgressState.Running => job.StartedAt is { } started ? $"Running for {Length(readAt - started)}" : "Running",
        _ when job.State != RequestState.Accepted => "Not sent to Tutti yet",
        _ => job.WaitingMessage is { } reason ? Short(reason) : "Waiting to start",
    };

    private string At(DateTimeOffset? time)
    {
        if (time is not { } ended)
        {
            return "earlier";
        }

        var local = TimeZoneInfo.ConvertTime(ended, clock.LocalTimeZone);
        return local.Date == clock.GetLocalNow().Date ? $"at {local:HH:mm}" : $"yesterday at {local:HH:mm}";
    }

    /// <summary>The same answer as text, for a channel that shows no list.</summary>
    private string Text(Progress progress)
    {
        var lines = progress.Items.Select(item => $"• {item.Title}: {item.Detail}")
            .Prepend(progress.Items.Count == 0 ? "Nothing is running or waiting, and nothing ended in the last 24 hours." : "How it’s going:");
        if (progress.TuttiStopped)
        {
            lines = lines.Append(progress.ReadAt is null ? "Tutti isn’t answering." : $"Tutti isn’t answering. Last read {At(progress.ReadAt)}.");
        }

        var text = string.Join('\n', lines);
        return text.Length <= Message.TextLength ? text : text[..(Message.TextLength - 1)] + "…";
    }
}
