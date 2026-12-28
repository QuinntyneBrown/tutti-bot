namespace TuttiBot.Host.Features.Settings;

/// <summary>What the owner found with the research profile's CLI.</summary>
public sealed record ContainmentPassed(string? Cli, bool ShellFails, bool FilesFail, bool ToolsUnavailable, bool OutputWritten);
