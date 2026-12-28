namespace TuttiBot.Application.Engine;

/// <summary>Why the agent does no work now, in Tutti's words.</summary>
/// <param name="Told">Tutti said so itself. Otherwise it follows from failed jobs (ADR 0017).</param>
/// <param name="Until">When it is expected to work again, if Tutti knows.</param>
public sealed record AgentPause(bool Told, string? Message, DateTimeOffset? Until = null);
