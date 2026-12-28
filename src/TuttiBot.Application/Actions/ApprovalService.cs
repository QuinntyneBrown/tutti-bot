using TuttiBot.Application.Changes;
using TuttiBot.Application.Recovery;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Chat;

namespace TuttiBot.Application.Actions;

/// <summary>Takes the owner's answers. No action kind leads here, so a model cannot approve anything (L2-036).</summary>
public sealed class ApprovalService(
    IApprovalStore approvals, IActionStore actions, ApprovalDrafter drafter, ActionGate gate, ChangeFeed changes, ICrashPoint crash,
    TimeProvider clock)
{
    /// <summary>Runs the action once if its content is still what <paramref name="digest"/> stands for.</summary>
    /// <param name="channel">Where the owner answers, for the log.</param>
    public ApprovalAnswer? Approve(Guid id, string digest, MessageChannel channel = MessageChannel.Ui)
    {
        crash.Reach(CrashPoints.BeforeApproval);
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
        else if (approvals.Approve(request, channel))
        {
            crash.Reach(CrashPoints.AfterApproval);
            Changed(request);
            gate.Run(action with { State = ActionState.Running });
            return new(true, approvals.Find(id)!);
        }

        Changed(request);
        return Approve(id, digest, channel);
    }

    /// <summary>Closes the request and its action. Nothing runs, whatever the content has become.</summary>
    public ApprovalAnswer? Decline(Guid id, MessageChannel channel = MessageChannel.Ui)
    {
        if (approvals.Find(id) is not { } request)
        {
            return null;
        }

        if (request.ExpiresAt <= clock.GetUtcNow()
            ? approvals.Close(request, ApprovalState.Expired, ActionState.Expired)
            : approvals.Close(request, ApprovalState.Declined, ActionState.Declined, channel))
        {
            Changed(request);
        }

        var now = approvals.Find(id)!;
        return new(now.State == ApprovalState.Declined, now.State == ApprovalState.Superseded ? approvals.PendingFor(now.ActionId) ?? now : now);
    }

    private void Changed(ApprovalRequest request) => changes.Publish("approvals", request.BotId);
}
