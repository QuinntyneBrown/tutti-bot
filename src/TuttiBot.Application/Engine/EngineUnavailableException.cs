namespace TuttiBot.Application.Engine;

/// <summary>Tutti could not be asked: stopped, not set up, busy or refusing the token. The request is kept.</summary>
public sealed class EngineUnavailableException(string message, EngineState state = EngineState.Unreachable, TimeSpan? retryAfter = null)
    : Exception(message)
{
    public EngineState State { get; } = state;

    public TimeSpan? RetryAfter { get; } = retryAfter;
}
