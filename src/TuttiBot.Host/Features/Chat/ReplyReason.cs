namespace TuttiBot.Host.Features.Chat;

/// <summary>Why a reply waits or will not come.</summary>
public enum ReplyReason
{
    /// <summary>The job waits in Tutti, or Tutti cannot be reached.</summary>
    Waiting,

    /// <summary>The owner has a step of the setup to do first.</summary>
    Setup,
    Paused,
    DailyLimit,
    StepLimit,
    InvalidAnswer,
}
