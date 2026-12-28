namespace TuttiBot.Application.Status;

/// <summary>Jobs wait because Tutti lacks a restricted profile (L2-051).</summary>
public sealed class ProfileCondition(ProfileStatus profiles) : IStatusSource
{
    public IEnumerable<SystemCondition> Read()
    {
        if (profiles.Thinking == ProfileState.Missing)
        {
            yield return Missing("tutti-bot-think");
        }

        if (profiles.Research == ProfileState.Missing)
        {
            yield return Missing("tutti-bot-research");
        }
    }

    private static SystemCondition Missing(string profile) => new(
        "profile",
        ConditionTone.Danger,
        $"Jobs are waiting: no computer has the agent profile {profile}. Tutti Bot won’t run them on any other profile.",
        "How to configure it",
        "/settings");
}
