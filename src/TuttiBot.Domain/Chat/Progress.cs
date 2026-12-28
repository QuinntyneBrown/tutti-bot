namespace TuttiBot.Domain.Chat;

/// <summary>What a progress answer listed. <see cref="ReadAt"/> is set when Tutti did not answer: the last time that it did.</summary>
public sealed record Progress(IReadOnlyList<ProgressItem> Items, bool TuttiStopped = false, DateTimeOffset? ReadAt = null);
