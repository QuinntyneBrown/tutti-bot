using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Status;

public interface IProfileUseStore
{
    /// <summary>A job of these purposes waits for a capability that no computer has.</summary>
    bool Misses(IReadOnlyList<RequestPurpose> purposes);

    /// <summary>A computer took a job of these purposes.</summary>
    bool Ran(IReadOnlyList<RequestPurpose> purposes);
}
