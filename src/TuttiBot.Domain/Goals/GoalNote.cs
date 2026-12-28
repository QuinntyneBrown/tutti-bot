namespace TuttiBot.Domain.Goals;

/// <summary>Progress that a bot noted on its goal. Notes are only ever added.</summary>
public sealed record GoalNote(Guid Id, Guid GoalId, DateTimeOffset At, string Text, bool Untrusted);
