namespace TuttiBot.Host.Features.Chat;

/// <summary>Whether a reply is still to come, and why it waits.</summary>
public sealed record ReplyState(bool Pending, string? Detail);
