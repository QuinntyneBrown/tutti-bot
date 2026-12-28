using TuttiBot.Application.Changes;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

/// <summary>Closes the requests that nobody answered in their time. Nothing of them runs (L2-037).</summary>
public sealed class ApprovalExpiry(IApprovalStore approvals, ChangeFeed changes, TimeProvider clock)
{
    public void Run()
    {
        foreach (var request in approvals.Pending().Where(request => request.ExpiresAt <= clock.GetUtcNow()))
        {
            if (approvals.Close(request, ApprovalState.Expired, ActionState.Expired))
            {
                changes.Publish("approvals", request.BotId);
            }
        }
    }
}
