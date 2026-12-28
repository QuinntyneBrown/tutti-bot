namespace TuttiBot.Domain.Records;

/// <summary>What every record that all bots share has (L2-023).</summary>
/// <param name="WrittenBy">The bot that last wrote it, or null for the owner.</param>
/// <param name="Source">Where it came from, in words or as an address.</param>
/// <param name="Untrusted">Written after reading outside text, and not yet confirmed by the owner.</param>
public abstract record SharedRecord(
    Guid Id, FollowUp? FollowUp, Guid? WrittenBy, string Source, DateTimeOffset WrittenAt, bool Untrusted)
{
    /// <summary>The last day up to <paramref name="today"/> on which its follow-up fell due, or null when none has.</summary>
    public virtual DateOnly? DueBy(DateOnly today) => FollowUp?.On <= today ? FollowUp.On : null;

    /// <summary>The first day in the range on which it is followed up or happens, or null when none is.</summary>
    public virtual DateOnly? DueIn(DateOnly from, DateOnly to) => DueBy(to) is { } due && due >= from ? due : null;
}
