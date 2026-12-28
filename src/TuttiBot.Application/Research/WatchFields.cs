namespace TuttiBot.Application.Research;

/// <summary>The fields of a watched item that a research prompt may hold (L2-052).</summary>
public sealed record WatchFields(Guid Id, string Description, string? Url, string? TargetPrice);
