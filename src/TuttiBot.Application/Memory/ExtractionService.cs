using TuttiBot.Application.Bots;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Think;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Chat;
using TuttiBot.Domain.Engine;
using TuttiBot.Domain.Memories;

namespace TuttiBot.Application.Memory;

/// <summary>
/// Has each conversation that went quiet read for memories (L2-016). More messages than one prompt holds are read by
/// one job after the other, in order.
/// </summary>
public sealed class ExtractionService(
    IMemoryStore memories,
    IEmbeddingModel model,
    IBotStore bots,
    CallBudget calls,
    JobFactory jobs,
    SecretGuard guard,
    RequestSignals signals,
    ChangeFeed changes,
    TimeProvider clock)
{
    private static readonly TimeSpan QuietPeriod = TimeSpan.FromMinutes(10);

    public void StartDue()
    {
        if (!model.Available)
        {
            return; // What it would find could not be compared with what is known.
        }

        var now = clock.GetUtcNow();
        foreach (var conversation in memories.Quiet(now - QuietPeriod))
        {
            if (bots.Find(conversation.BotId) is { Status: BotStatus.Active }
                && (conversation.Last is not { State: ExtractionState.Failed } failed || failed.NextTryAt <= now))
            {
                Start(conversation);
            }
        }
    }

    private void Start(QuietConversation conversation)
    {
        var unread = memories.Unread(conversation.BotId);
        var useful = unread.Where(message => !message.Untrusted && !message.TooLong && message.Sender != Sender.Host && !guard.Holds(message.Text)).ToList();
        if (useful.Count == 0)
        {
            memories.Skip(conversation.BotId, [.. unread.Select(message => message.Id)]);
            return;
        }

        // A bot without a call left is asked again at each tick, and the messages wait.
        if (!calls.TryReserve(conversation.BotId))
        {
            return;
        }

        var (prompt, taken) = ExtractionPrompt.Write(useful);
        var batch = new ExtractionBatch(
            Guid.NewGuid(), conversation.BotId, conversation.Id, unread[0].Id, useful[taken - 1].Id, ExtractionState.Open,
            conversation.Last is { State: ExtractionState.Failed } failed ? failed.Attempts + 1 : 1);
        memories.Start(batch, jobs.Draft(new JobSpec(conversation.BotId, RequestPurpose.Extract, prompt)
        {
            Schema = ExtractionSchema.Json,
            ConversationId = conversation.Id,
            BatchId = batch.Id,
        }));
        signals.SendNow();
        changes.Publish("work", conversation.BotId);
    }
}
