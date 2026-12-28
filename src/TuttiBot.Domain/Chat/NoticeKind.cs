namespace TuttiBot.Domain.Chat;

/// <summary>What a message is about that the owner did not ask for.</summary>
public enum NoticeKind
{
    /// <summary>A bot's own message, or something the host could not do.</summary>
    Plain,
    DailyLimit,
    StalledJob,
    UnclearOutcome,
}
