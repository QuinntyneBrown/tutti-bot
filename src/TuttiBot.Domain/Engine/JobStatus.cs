namespace TuttiBot.Domain.Engine;

/// <summary>Tutti's statuses, as docs/client-api names them.</summary>
public enum JobStatus
{
    Blocked,
    Queued,
    Running,
    Succeeded,
    Failed,
    Cancelled,
}
