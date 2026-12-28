using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Changes;

public interface ICheckMarkerStore
{
    string? Find(Guid botId, string check);

    /// <summary>
    /// Saves the wake-up, if there is one, and moves the markers and the watched items in one transaction.
    /// </summary>
    void Save(
        Guid botId, WakeUp? wakeUp, IReadOnlyDictionary<string, string> markers, IReadOnlyDictionary<Guid, DateTimeOffset>? nextChecks = null);
}
