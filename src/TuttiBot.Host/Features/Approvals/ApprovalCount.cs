namespace TuttiBot.Host.Features.Approvals;

/// <summary>How many requests wait, and the newest of them, which the UI announces when it is new.</summary>
public sealed record ApprovalCount(int Waiting, ApprovalView? Newest);
