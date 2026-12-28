namespace TuttiBot.Application.Actions;

public interface IActionLogReader
{
    /// <summary>The last ended first.</summary>
    /// <param name="page">From 1.</param>
    ActionLogPage Page(ActionLogFilter filter, int page);

    ActionLogEntry? Find(long id);
}
