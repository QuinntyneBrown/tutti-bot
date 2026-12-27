namespace TuttiBot.Application.Think;

public sealed record PromptPart(string Heading, string Text, int Priority = 0, string? Source = null);
