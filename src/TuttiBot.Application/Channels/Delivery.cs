using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Chat;

namespace TuttiBot.Application.Channels;

/// <summary>One message, request to approve or notice of the whole host, on its way to the owner on one channel.</summary>
/// <param name="Text">What the message says; null for a request.</param>
/// <param name="Request">What waits for the owner; null for a message.</param>
public sealed record Delivery(
    Guid Id, NoticeChannel Channel, string BotName, string? Text, ActionContent? Request, DateTimeOffset? ExpiresAt, NoticeKind? Notice = null)
{
    /// <summary>Only notices may leave the app on a different channel. Chat and command replies remain private.</summary>
    public bool CanFallBack { get; init; }

    public Guid? ApprovalId { get; init; }

    /// <summary>The ID that the message has at WhatsApp, chosen here so that its echo is known (L2-047).</summary>
    public string OutgoingId => $"3EB0{Id.ToString("N")[..18].ToUpperInvariant()}";
}
