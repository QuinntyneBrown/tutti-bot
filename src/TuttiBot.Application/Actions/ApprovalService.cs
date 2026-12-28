using TuttiBot.Application.Changes;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

/// <summary>Takes the owner's answers. No action kind leads here, so a model cannot approve anything (L2-036).</summary>
public sealed class ApprovalService(
    IApprovalStore approvals, IActionStore actions, ApprovalDrafter drafter, ActionGate gate, ChangeFeed changes, TimeProvider clock)
{
    /// <summary>Runs the action once if its content is still what <paramref name="digest"/> stands for.</summary>
    public ApprovalAnswer? Approve(Guid id, string digest)
    {
        if (approvals.Find(id) is not { } request)
        {
            return null;
        }

        if (request.State == ApprovalState.Superseded)
        {
            return new(false, approvals.PendingFor(request.ActionId) ?? request);
        }

        if (request.State != ApprovalState.Pending)
        {
            // The same answer again: it is still approved, and nothing more runs.
            return new(request.State == ApprovalState.Approved && request.Digest == digest, request);
        }

        var action = actions.Find(request.ActionId)!;
        if (request.ExpiresAt <= clock.GetUtcNow())
        {
            approvals.Close(request, ApprovalState.Expired, ActionState.Expired);
        }
        else if (ContentDigest.Of(drafter.Content(action)) != request.Digest)
        {
            approvals.Supersede(request, drafter.Draft(action));
        }
        else if (request.Digest != digest)
        {
            return new(false, request);
        }
        else if (approvals.Approve(request))
        {
            Changed(request);
            gate.Run(action with { State = ActionState.Running });
            return new(true, approvals.Find(id)!);
        }

        Changed(request);
        return Approve(id, digest);
    }

    /// <summary>Closes the request and its action. Nothing runs, whatever the content has become.</summary>
    public ApprovalAnswer? Decline(Guid id)
    {
        if (approvals.Find(id) is not { } request)
        {
            return null;
        }

        var closed = request.ExpiresAt <= clock.GetUtcNow() ? ApprovalState.Expired : ApprovalState.Declined;
        if (approvals.Close(request, closed, closed == ApprovalState.Expired ? ActionState.Expired : ActionState.Declined))
        {
            Changed(request);
        }

        var now = approvals.Find(id)!;
        return new(now.State == ApprovalState.Declined, now.State == ApprovalState.Superseded ? approvals.PendingFor(now.ActionId) ?? now : now);
    }

    /// <summary>Takes up approved actions that a stop left unfinished.</summary>
    public void Resume()
    {
        foreach (var action in approvals.ApprovedAndRunning())
        {
            gate.Resume(action);
        }
    }

    private void Changed(ApprovalRequest request) => changes.Publish("approvals", request.BotId);
}
