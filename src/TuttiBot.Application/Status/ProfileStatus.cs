using TuttiBot.Application.Engine;
using TuttiBot.Application.Research;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Status;

/// <summary>Whether Tutti has the two restricted profiles, told from what became of the jobs that need them.</summary>
public sealed class ProfileStatus(IProfileUseStore uses, ContainmentRecord containment)
{
    public ProfileState Thinking => Of(JobFactory.ThinkingPurposes);

    public ProfileState Research =>
        !containment.Passed ? ProfileState.Off
        : uses.Misses([RequestPurpose.Research]) ? ProfileState.Missing
        : ProfileState.On;

    private ProfileState Of(IReadOnlyList<RequestPurpose> purposes) =>
        uses.Misses(purposes) ? ProfileState.Missing
        : uses.Ran(purposes) ? ProfileState.Available
        : ProfileState.Unknown;
}
