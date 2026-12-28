using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Chat;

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

    /// <summary>Moves a Proposed action to Waiting with its request.</summary>
    void Ask(ApprovalRequest request);

    /// <summary>Moves a pending request to Approved and its action to Running. False, changing nothing, if either has moved.</summary>
    bool Approve(ApprovalRequest request, MessageChannel channel);

    /// <summary>Closes a pending request and its waiting action.</summary>
    /// <param name="channel">Where the owner answered; null when nobody did.</param>
    bool Close(ApprovalRequest request, ApprovalState state, ActionState action, MessageChannel? channel = null);

    /// <summary>Replaces a pending request; the action keeps waiting.</summary>
    void Supersede(ApprovalRequest old, ApprovalRequest fresh);

    /// <summary>
    /// Ends an approved action that has not run as Failed and saves the same action anew with its own request, because
    /// a Running action never waits again (L2-035).
    /// </summary>
    void AskAnew(BotAction old, BotAction again, ApprovalRequest fresh);

    /// <summary>Saves a waiting action with its request that repeats a failed one. Changes nothing if one does already.</summary>
    void AskAgain(BotAction failed, BotAction again, ApprovalRequest fresh);

    /// <summary>The last request of the action that repeats this one, or null.</summary>
    ApprovalRequest? RetryOf(Guid actionId);
}
