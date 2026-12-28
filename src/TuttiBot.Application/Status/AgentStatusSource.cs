using TuttiBot.Application.Engine;

namespace TuttiBot.Application.Status;

/// <summary>The agent is signed out, at its limit or keeps failing (L2-059).</summary>
public sealed class AgentStatusSource(AgentStateMonitor agent) : IStatusSource
{
    private const int SummaryLength = 300;

    public IEnumerable<SystemCondition> Read()
    {
        if (agent.Pause is { } pause)
        {
            yield return new("agent", ConditionTone.Warning, Text(pause), "Open health", "/health");
        }
    }

    private static string Text(AgentPause pause) => pause switch
    {
        { Told: true, Until: not null } => $"Tutti says: “{pause.Message}” Proactive work resumes then. Your messages are saved.",
        { Told: true } => $"Tutti says: “{pause.Message}” Proactive work is paused. Your messages are saved.",
        { Message: { } summary } =>
            $"The last 3 jobs failed: “{(summary.Length <= SummaryLength ? summary : summary[..SummaryLength] + "…")}” Proactive work is paused.",
        _ => "The last 3 jobs failed. Proactive work is paused.",
    };
}
