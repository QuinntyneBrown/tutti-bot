using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

/// <summary>The files kept with an action in the data folder.</summary>
public interface IActionFiles
{
    /// <summary>The files as they are now, read again at each call.</summary>
    IReadOnlyList<ActionFile> Of(Guid actionId);

    /// <summary>Gives another action a copy of the files.</summary>
    void Copy(Guid from, Guid to);
}
