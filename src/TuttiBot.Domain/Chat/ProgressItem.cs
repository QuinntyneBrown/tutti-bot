namespace TuttiBot.Domain.Chat;

/// <summary>One job or action of a progress answer. <see cref="Detail"/> holds Tutti's waiting reason where there is one.</summary>
public sealed record ProgressItem(string Title, ProgressState State, string Detail);
