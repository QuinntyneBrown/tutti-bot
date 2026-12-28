namespace TuttiBot.Application.Engine;

public interface IAgentStateStore
{
    /// <summary>What Tutti says of the last job that waits for an agent that is signed out or at its limit.</summary>
    AgentPause? Waiting(DateTimeOffset now);

    /// <summary>The summary and the time of the last failure when the last <paramref name="count"/> jobs that ended all failed.</summary>
    (string? Summary, DateTimeOffset At)? FailedInARow(int count);
}
