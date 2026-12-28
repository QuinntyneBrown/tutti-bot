namespace TuttiBot.Host.Features.Chat;

/// <summary>Why a reply waits or will not come.</summary>
public enum ReplyReason
{
    /// <summary>The job waits in Tutti, or Tutti cannot be reached.</summary>
    Waiting,
    Paused,
    DailyLimit,
    StepLimit,
    InvalidAnswer,
}
