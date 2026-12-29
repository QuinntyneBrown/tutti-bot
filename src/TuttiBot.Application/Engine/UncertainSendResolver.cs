using TuttiBot.Application.Changes;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

/// <summary>Applies the owner's decision for an uncertain job send that has no confirmed job ID (L2-029 AC4).</summary>
public sealed class UncertainSendResolver(
    IEngineRequestStore requests,
    JobFactory jobs,
    JobUpdates updates,
    RequestSignals signals,
    ChangeFeed changes)
{
    public bool Abandon(Guid requestId)
    {
        if (requests.Find(requestId) is not { State: RequestState.Unknown, JobId: null, Withdrawn: false } existing)
        {
            return false;
        }

        updates.Change(requestId, saved => saved.State == RequestState.Unknown && saved.JobId is null
            ? saved with { State = RequestState.Cancelled, NextTryAt = null }
            : saved);
        signals.Ended(requestId);
        changes.Publish("work", existing.BotId);
        return true;
    }

    public Guid? Resend(Guid requestId)
    {
        if (requests.Find(requestId) is not { State: RequestState.Unknown, JobId: null, Withdrawn: false } existing)
        {
            return null;
        }

        if (existing.Body.Length == 0)
        {
            return null;
        }

        var next = jobs.Again(existing);
        updates.Change(requestId, saved => saved.State == RequestState.Unknown && saved.JobId is null
            ? saved with { State = RequestState.Cancelled, NextTryAt = null }
            : saved);
        requests.Add(next);
        signals.Ended(requestId);
        signals.SendNow();
        changes.Publish("work", existing.BotId);
        return next.Id;
    }
}
