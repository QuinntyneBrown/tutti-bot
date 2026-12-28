namespace TuttiBot.Domain.Chat;

/// <summary>In the order in which a progress answer lists them.</summary>
public enum ProgressState
{
    Running,
    Queued,
    Waiting,
    Done,
    Failed,
}
