namespace TuttiBot.Application.Records;

/// <summary>A goal or record whose follow-up day has come.</summary>
public sealed record DueFollowUp(Guid Id, DateOnly On, string What, bool Untrusted);
