namespace TuttiBot.Application.Settings;

public static class SettingKeys
{
    /// <summary>The least similarity, 0 to 1, for a memory to be recalled.</summary>
    public const string SimilarityFloor = "memory.similarity-floor";

    /// <summary>The mail server, account and owner's address as JSON; the password is not in it (L2-048).</summary>
    public const string Email = "channels.email";

    /// <summary>Where notices go besides this app: ui, whatsapp or email (L2-045).</summary>
    public const string Notices = "channels.notices";

    /// <summary>The owner's WhatsApp number, "+" and digits (L2-046).</summary>
    public const string OwnerNumber = "channels.owner-number";

    /// <summary>"1" while a WhatsApp account is linked.</summary>
    public const string WhatsAppLinked = "channels.whatsapp-linked";

    /// <summary>How many messages of others were dropped (L2-047).</summary>
    public const string WhatsAppDropped = "channels.whatsapp-dropped";

    /// <summary>When the owner last wrote on WhatsApp.</summary>
    public const string WhatsAppLastMessage = "channels.whatsapp-last-message";

    public const string EngineAddress = "engine.address";

    /// <summary>What Tutti calls this client.</summary>
    public const string EngineClientName = "engine.client-name";

    /// <summary>"1" from Tutti's 401 until it accepts a token.</summary>
    public const string EngineTokenRejected = "engine.token-rejected";

    /// <summary>When Tutti last answered, to the minute.</summary>
    public const string EngineReadAt = "engine.read-at";

    /// <summary>How many hours a request waits for the owner.</summary>
    public const string ApprovalLifetime = "approvals.lifetime-hours";

    /// <summary>The ID of the bot that gets what is addressed to none.</summary>
    public const string DefaultBot = "bots.default";

    /// <summary>When the owner acknowledged what leaves the computer (L2-053).</summary>
    public const string DataAcknowledgedAt = "data.acknowledged-at";

    /// <summary>The CLI and date of the owner's containment check; research waits for it (L2-051).</summary>
    public const string ContainmentCheck = "research.containment";

    /// <summary>When the owner measured the reply delay with a real Tutti; "unmeasured" until then (L2-070).</summary>
    public const string DelayMeasured = "chat.delay-measured";
}
