namespace TuttiBot.Application.Changes;

public interface IStalledJobStore
{
    /// <summary>The bot's jobs that were not reported yet, oldest first.</summary>
    /// <param name="silentSince">A job that runs is stalled if neither its status nor any output is later.</param>
    /// <param name="queuedSince">A job in the queue is stalled if its status is not later.</param>
    IReadOnlyList<StalledJob> Stalled(Guid botId, DateTimeOffset silentSince, DateTimeOffset queuedSince);
}
