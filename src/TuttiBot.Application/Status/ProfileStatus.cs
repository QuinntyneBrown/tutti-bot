using TuttiBot.Application.Engine;
using TuttiBot.Application.Settings;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Status;

/// <summary>Whether Tutti has the two restricted profiles, told from what became of the jobs that need them.</summary>
public sealed class ProfileStatus(IProfileUseStore uses, ISettingStore settings)
{
    public ProfileState Thinking => Of(JobFactory.ThinkingPurposes);

    public ProfileState Research =>
        settings.Get(SettingKeys.ContainmentCheck) is null ? ProfileState.Off : Of([RequestPurpose.Research]);

    private ProfileState Of(IReadOnlyList<RequestPurpose> purposes) =>
        uses.Misses(purposes) ? ProfileState.Missing
        : uses.Ran(purposes) ? ProfileState.Available
        : ProfileState.Unknown;
}
