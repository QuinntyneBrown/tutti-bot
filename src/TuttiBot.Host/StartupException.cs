namespace TuttiBot.Host;

/// <summary>A reason not to start, with the exit code that names it.</summary>
public sealed class StartupException(int exitCode, string message) : Exception(message)
{
    public const int AlreadyRunning = 2;
    public const int PortTaken = 3;

    public int ExitCode { get; } = exitCode;
}
