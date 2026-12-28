namespace TuttiBot.Domain.Memories;

/// <summary>What a memory was learned from, where the owner reads it.</summary>
public enum MemoryOrigin
{
    /// <summary>One message of the owner on this computer.</summary>
    Message,

    /// <summary>One message of the owner by WhatsApp.</summary>
    WhatsApp,

    /// <summary>Several messages, or one of the bot.</summary>
    Chat,
    Meeting,

    /// <summary>Its messages are gone.</summary>
    Unknown,
}
