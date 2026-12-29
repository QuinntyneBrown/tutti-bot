using TuttiBot.Application.Engine;

namespace TuttiBot.Application.Status;

/// <summary>Work waits because Tutti does not answer (L2-058). With nothing waiting there is nothing to tell.</summary>
public sealed class EngineStatusSource(EngineStatus engine, IEngineRequestStore requests) : IStatusSource
{
    public IEnumerable<SystemCondition> Read()
    {
        if (engine.State == EngineState.TokenRejected)
        {
            yield return new(
                "tutti",
                ConditionTone.Danger,
                "Tutti rejected the client token (401). Sending is paused until you replace it.",
                "Replace token",
                "/settings");
            yield break;
        }

        if (engine.State != EngineState.Unreachable)
        {
            yield break;
        }

        var unsent = requests.DueToSend(DateTimeOffset.MaxValue).Count;
        if (unsent > 0 || requests.Accepted().Count > 0)
        {
            // Without the time of the next try, which would read the banner out again at each one.
            yield return new(
                "tutti",
                ConditionTone.Danger,
                unsent switch
                {
                    0 => "Tutti is stopped. The jobs it has are read again as soon as it answers.",
                    1 => "Tutti is stopped. 1 job is kept unsent and will be sent once. It is tried again by itself.",
                    _ => $"Tutti is stopped. {unsent} jobs are kept unsent and will be sent once. It is tried again by itself.",
                },
                "Open health",
                "/health");
        }
    }
}
