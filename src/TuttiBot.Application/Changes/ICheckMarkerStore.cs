using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Changes;

public interface ICheckMarkerStore
{
    string? Find(Guid botId, string check);

    /// <summary>Saves the wake-up, if there is one, and all that each check's result moves, in one transaction.</summary>
    /// <param name="results">By the name of the check.</param>
    void Save(Guid botId, WakeUp? wakeUp, IReadOnlyDictionary<string, CheckResult> results);
}
