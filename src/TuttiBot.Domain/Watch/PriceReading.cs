namespace TuttiBot.Domain.Watch;

/// <summary>A price as a page showed it once. It is never changed.</summary>
/// <param name="Source">The address of the page.</param>
public sealed record PriceReading(Guid Id, Guid WatchItemId, Price Price, DateTimeOffset ReadAt, string Source);
