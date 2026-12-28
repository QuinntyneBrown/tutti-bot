using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

/// <summary>Each change of a request and of its action is one transaction, so both move or neither does.</summary>
public interface IApprovalStore
{
    ApprovalRequest? Find(Guid id);

    ApprovalRequest? PendingFor(Guid actionId);

    /// <summary>The requests that wait for the owner, newest first.</summary>
    IReadOnlyList<ApprovalRequest> Pending();

    /// <summary>The requests that expired since then, the last one first.</summary>
    IReadOnlyList<ApprovalRequest> Expired(DateTimeOffset since);

    /// <summary>The content the owner approved for the action, or null.</summary>
    ActionContent? Approved(Guid actionId);

    /// <summary>Actions that were approved and have not ended.</summary>
    IReadOnlyList<BotAction> ApprovedAndRunning();

    /// <summary>Moves a Proposed action to Waiting with its request.</summary>
    void Ask(ApprovalRequest request);

    /// <summary>Moves a pending request to Approved and its action to Running. False, changing nothing, if either has moved.</summary>
    bool Approve(ApprovalRequest request);

    /// <summary>Closes a pending request and its waiting action.</summary>
    bool Close(ApprovalRequest request, ApprovalState state, ActionState action);

    /// <summary>Replaces a pending request; the action keeps waiting.</summary>
    void Supersede(ApprovalRequest old, ApprovalRequest fresh);

    /// <summary>
    /// Ends an approved action that has not run as Failed and saves the same action anew with its own request, because
    /// a Running action never waits again (L2-035).
    /// </summary>
    void AskAnew(BotAction old, BotAction again, ApprovalRequest fresh);
}
