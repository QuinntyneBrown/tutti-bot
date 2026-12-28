namespace TuttiBot.Domain.Wake;

/// <summary>
/// One thing a check found, in words for the bot. <see cref="Outside"/> holds text that came from outside, such as
/// a web page, and <see cref="Source"/> says from where; a prompt shows it as data only.
/// </summary>
public sealed record DetectedChange(string Text, string? Outside = null, string? Source = null)
{
    /// <summary>The job whose end this is.</summary>
    public EndedJob? Job { get; init; }
}
