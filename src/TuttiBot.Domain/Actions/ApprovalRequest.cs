namespace TuttiBot.Domain.Actions;

/// <summary>The exact content of a Waiting action as the owner is shown it, bound by its digest (L2-036).</summary>
public sealed record ApprovalRequest(
    Guid Id,
    Guid BotId,
    Guid ActionId,
    string Reason,
    ActionContent Content,
    ApprovalState State,
    DateTimeOffset ExpiresAt,
    bool Untrusted = false)
{
    public static readonly TimeSpan DefaultLifetime = TimeSpan.FromHours(24);

    public string Digest { get; } = ContentDigest.Of(Content);
}
