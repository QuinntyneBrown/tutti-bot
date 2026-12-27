namespace TuttiBot.Application.Engine;

/// <summary>Tutti answered and refused this request, so sending it again would not help.</summary>
public sealed class EngineRefusedException(int status, string message) : Exception(message)
{
    public int Status { get; } = status;
}
