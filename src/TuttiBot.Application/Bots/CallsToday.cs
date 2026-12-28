namespace TuttiBot.Application.Bots;

/// <summary>What a bot used of its daily limit.</summary>
/// <param name="LastAt">When the last call was reserved, or null while there was none.</param>
public sealed record CallsToday(int Used, DateTimeOffset? LastAt);
