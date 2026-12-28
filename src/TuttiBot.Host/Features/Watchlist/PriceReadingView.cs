namespace TuttiBot.Host.Features.Watchlist;

/// <param name="Source">The address of the page it was read from.</param>
public sealed record PriceReadingView(Guid Id, decimal Amount, string Currency, DateTimeOffset ReadAt, string Source);
