using TuttiBot.Application.Actions;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Chat;

namespace TuttiBot.Application.Tests;

/// <summary>Keeps the requests the gate makes and moves their actions to Waiting. Nothing is ever approved.</summary>
internal sealed class ListedApprovals(IActionStore actions) : IApprovalStore, IActionFiles
{
    public List<ApprovalRequest> Asked { get; } = [];

    public ApprovalRequest? Find(Guid id) => Asked.SingleOrDefault(request => request.Id == id);

    public ApprovalRequest? PendingFor(Guid actionId) => Asked.SingleOrDefault(request => request.ActionId == actionId);

    public IReadOnlyList<ApprovalRequest> Pending() => Asked;

    public IReadOnlyList<ApprovalRequest> Expired(DateTimeOffset since) => [];

    public ActionContent? Approved(Guid actionId) => null;

    public IReadOnlyList<ActionFile> Of(Guid actionId) => [];

    public void Ask(ApprovalRequest request)
    {
        Asked.Add(request);
        actions.TryTransition(request.ActionId, ActionState.Proposed, ActionState.Waiting);
    }

    public bool Approve(ApprovalRequest request, MessageChannel channel) => throw new NotSupportedException();

    public bool Close(ApprovalRequest request, ApprovalState state, ActionState action, MessageChannel? channel = null) => throw new NotSupportedException();

    public void Supersede(ApprovalRequest old, ApprovalRequest fresh) => throw new NotSupportedException();

    public void AskAnew(BotAction old, BotAction again, ApprovalRequest fresh) => throw new NotSupportedException();

    public void Copy(Guid from, Guid to) => throw new NotSupportedException();

    public bool TryKeep(Guid actionId, IReadOnlyList<string> paths) => throw new NotSupportedException();

    public byte[] Read(Guid actionId, ActionFile file) => throw new NotSupportedException();

    public void AskAgain(BotAction failed, BotAction again, ApprovalRequest fresh) => throw new NotSupportedException();

    public ApprovalRequest? RetryOf(Guid actionId) => throw new NotSupportedException();
}
