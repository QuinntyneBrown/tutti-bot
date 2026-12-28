namespace TuttiBot.Domain.Actions;

/// <summary>One file kept with an action, and what it held when it was shown.</summary>
public sealed record ActionFile(string Name, long Size, string Sha256);
