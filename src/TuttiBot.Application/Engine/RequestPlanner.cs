using TuttiBot.Application.Changes;
using TuttiBot.Application.Chat;
using TuttiBot.Domain.Chat;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

/// <summary>Saves a request once the ones it comes after allow it, then has it sent (L2-028).</summary>
public sealed class RequestPlanner(
    JobFactory jobs,
    IEngineRequestStore requests,
    IChatStore chats,
    RequestSignals signals,
    ChangeFeed changes,
    TimeProvider clock)
{
    /// <summary>
    /// The saved request, or null while an earlier one has no job yet or, when the prompt reads their results,
    /// has not succeeded. One that is over a limit is saved as Refused, is never sent, and the owner is told.
    /// </summary>
    public EngineRequest? Plan(JobSpec spec)
    {
        if (spec.After.Any(earlier => earlier.JobId is null || (spec.ReadsResults && earlier.State != RequestState.Succeeded)))
        {
            return null;
        }

        var request = jobs.Draft(spec);
        requests.Add(request);
        if (request.State == RequestState.Refused)
        {
            chats.Add(new Message(
                Guid.NewGuid(), spec.BotId, Sender.Host, MessageChannel.Ui,
                "I didn’t start that job, because it holds more text than one job can take.", clock.GetUtcNow()));
            changes.Publish("messages", spec.BotId);
        }
        else
        {
            signals.SendNow();
        }

        changes.Publish("work", spec.BotId);
        return request;
    }
}
