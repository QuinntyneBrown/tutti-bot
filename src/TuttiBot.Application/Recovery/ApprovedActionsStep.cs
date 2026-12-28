using TuttiBot.Application.Actions;

namespace TuttiBot.Application.Recovery;

/// <summary>Runs approved actions whose handler had not finished, where that is safe.</summary>
public sealed class ApprovedActionsStep(ApprovalService approvals) : IRecoveryStep
{
    public int Order => 50;

    public void Run() => approvals.Resume();
}
