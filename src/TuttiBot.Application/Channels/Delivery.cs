using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Channels;

/// <summary>One message, or one request to approve, on its way to the owner on one channel.</summary>
/// <param name="Text">What the message says; null for a request.</param>
/// <param name="Request">What waits for the owner; null for a message.</param>
public sealed record Delivery(Guid Id, NoticeChannel Channel, string BotName, string? Text, ActionContent? Request, DateTimeOffset? ExpiresAt)
{
    /// <summary>The ID that the message has at WhatsApp, chosen here so that its echo is known (L2-047).</summary>
    public string OutgoingId => $"3EB0{Id.ToString("N")[..18].ToUpperInvariant()}";
}
