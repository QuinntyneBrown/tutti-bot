using TuttiBot.Application.Actions;

namespace TuttiBot.Application.Recovery;

/// <summary>Closes requests whose time passed while the host was off, before any answer is taken.</summary>
public sealed class ExpiredApprovalsStep(ApprovalExpiry expiry) : IRecoveryStep
{
    public int Order => 10;

    public void Run() => expiry.Run();
}
