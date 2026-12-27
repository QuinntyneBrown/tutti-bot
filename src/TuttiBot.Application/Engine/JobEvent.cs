namespace TuttiBot.Application.Engine;

/// <summary>One server-sent event of a job's stream.</summary>
public sealed record JobEvent(string? Id, string Type, string Data);
