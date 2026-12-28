namespace TuttiBot.Application.Channels;

/// <summary>What the host remembers of the messages that WhatsApp passed on, besides the owner's own in their chats.</summary>
public interface IWhatsAppInboxStore
{
    /// <summary>How many messages of others were dropped.</summary>
    int Dropped { get; }

    /// <summary>When the owner last wrote.</summary>
    DateTimeOffset? LastAt { get; }

    /// <summary>The host sent this message itself, or has already handled it.</summary>
    bool Knows(string id);

    /// <summary>Counts a message once. Nothing of it is kept but its ID.</summary>
    void Drop(string id);

    bool Reserve(Guid requestId, string digest);

    Guid? Request(string digest);

    void Reply(string id, string text);
}
