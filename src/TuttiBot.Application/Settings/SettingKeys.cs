namespace TuttiBot.Application.Settings;

public static class SettingKeys
{
    public const string EngineAddress = "engine.address";

    /// <summary>When Tutti last answered, to the minute.</summary>
    public const string EngineReadAt = "engine.read-at";

    /// <summary>The CLI and date of the owner's containment check; research waits for it (L2-051).</summary>
    public const string ContainmentCheck = "research.containment";

    /// <summary>When the owner measured the reply delay with a real Tutti; "unmeasured" until then (L2-070).</summary>
    public const string DelayMeasured = "chat.delay-measured";
}
