namespace TuttiBot.Domain.Records;

/// <summary>The day a record is due and the bots that are woken for it, at least one.</summary>
public sealed record FollowUp(DateOnly On, IReadOnlyList<Guid> BotIds);
