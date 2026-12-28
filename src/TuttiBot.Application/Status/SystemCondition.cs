namespace TuttiBot.Application.Status;

/// <summary>Something that holds until it is put right, shown as a banner on every screen.</summary>
/// <param name="Kind">Names the condition for the UI and the tests.</param>
/// <param name="Link">The screen that <paramref name="Action"/> opens.</param>
public sealed record SystemCondition(string Kind, ConditionTone Tone, string Text, string? Action = null, string? Link = null);
