using TuttiBot.Domain.Watch;

namespace TuttiBot.Host.Features.Watchlist;

/// <param name="Unconfirmed">Written after outside text was read, until the owner confirms it.</param>
/// <param name="AtTarget">The last price is at or below the target, in the same currency.</param>
/// <param name="Prices">The newest first.</param>
public sealed record WatchItemView(
    Guid Id, string Description, string? Url, WatchInterval Interval, DateTimeOffset NextCheckAt, Price? Target, bool Unconfirmed,
    bool AtTarget, IReadOnlyList<PriceReadingView> Prices)
{
    public static WatchItemView Of(WatchItem item, IEnumerable<PriceReading> readings)
    {
        var prices = readings.Where(reading => reading.WatchItemId == item.Id).ToList();
        return new(
            item.Id, item.Description, item.Url, item.Interval, item.NextCheckAt, item.Target, item.Untrusted,
            item.Target is { } target && prices.FirstOrDefault()?.Price is { } last && last.Currency == target.Currency && last.Amount <= target.Amount,
            [.. prices.Select(reading => new PriceReadingView(
                reading.Id, reading.Price.Amount, reading.Price.Currency, reading.ReadAt, reading.Source))]);
    }
}
