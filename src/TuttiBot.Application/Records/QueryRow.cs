namespace TuttiBot.Application.Records;

/// <summary>One record as a bot reads it.</summary>
public sealed record QueryRow(string Text, bool Untrusted);
