using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

/// <summary>The files kept with an action in the data folder.</summary>
public interface IActionFiles
{
    /// <summary>The files as they are now, read again at each call.</summary>
    IReadOnlyList<ActionFile> Of(Guid actionId);

    /// <summary>Keeps a copy of each file, whose names differ, in place of any kept before. False, keeping none, when they are too large.</summary>
    /// <exception cref="IOException">One could not be read.</exception>
    bool TryKeep(Guid actionId, IReadOnlyList<string> paths);

    /// <summary>The bytes of a kept file.</summary>
    /// <exception cref="IOException">They are no longer those of <paramref name="file"/>.</exception>
    byte[] Read(Guid actionId, ActionFile file);

    /// <summary>Gives another action a copy of the files.</summary>
    void Copy(Guid from, Guid to);
}
