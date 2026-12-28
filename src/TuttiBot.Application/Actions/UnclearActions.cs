using TuttiBot.Application.Changes;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

/// <summary>The actions of which nobody knows whether they happened, and the owner's wish to try one again (L2-038).</summary>
public sealed class UnclearActions(
    IOutsideAttemptStore attempts, IApprovalStore approvals, ApprovalDrafter drafter, IActionFiles files, ChangeFeed changes)
{
    /// <summary>Those that ended since then and were not tried again, the last one first, with exactly what was sent.</summary>
    public IEnumerable<(ApprovalRequest Request, DateTimeOffset At)> Since(DateTimeOffset since) =>
        attempts.Unclear().Where(action => action.EndedAt >= since).Select(action => (Shown(action), action.EndedAt!.Value));

    /// <summary>
    /// Saves a new action with the same content that waits for its own approval, whatever the policy says. The same
    /// wish again gives the request it already made. Null if the action has no unclear outcome.
    /// </summary>
    public ApprovalRequest? TryAgain(Guid actionId)
    {
        if (approvals.RetryOf(actionId) is { } made)
        {
            return made;
        }

        if (attempts.Unclear().SingleOrDefault(action => action.Id == actionId) is not { } old)
        {
            // A concurrent retry can remove the action from Unclear after the first lookup.
            return approvals.RetryOf(actionId);
        }

        var again = old with
        {
            Id = Guid.NewGuid(), State = ActionState.Waiting, Values = approvals.Approved(old.Id)?.Values ?? old.Values, EndedAt = null,
        };
        files.Copy(old.Id, again.Id);
        approvals.AskAgain(old, again, drafter.Draft(again));
        changes.Publish("approvals", old.BotId);
        return approvals.RetryOf(actionId);
    }

    private ApprovalRequest Shown(BotAction action) => new(
        action.Id, action.BotId, action.Id, action.Reason, approvals.Approved(action.Id) ?? drafter.Content(action), ApprovalState.Approved,
        action.EndedAt!.Value, action.Tainted);
}
