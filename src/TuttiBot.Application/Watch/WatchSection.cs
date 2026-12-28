using System.Globalization;
using TuttiBot.Application.Think;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Wake;
using TuttiBot.Domain.Watch;

namespace TuttiBot.Application.Watch;

/// <summary>
/// What the bot watches. A last price is a number, a currency code and a time, which cannot hold instructions; the
/// address it came from is outside text and stays out (ADR 0024).
/// </summary>
public sealed class WatchSection(IWatchStore items) : IPromptSection
{
    private const string Heading = "What you watch";

    public IEnumerable<PromptPart> Parts(Bot bot, WakeUp wakeUp)
    {
        // A research time leaves out earlier results, so it leaves out the prices too (L2-009).
        var prices = wakeUp.Origin == WakeOrigin.Research ? [] : items.LastReadings(bot.Id).ToDictionary(reading => reading.WatchItemId);
        return items.List(bot.Id).Select(item => new PromptPart(
            Heading, Line(item, prices.GetValueOrDefault(item.Id)), 2, item.Untrusted ? "watched item" : null));
    }

    private static string Line(WatchItem item, PriceReading? last) =>
        $"- [{item.Id}] {item.Description}, {item.Interval.ToString().ToLowerInvariant()}"
        + (item.Url is null ? "" : $", {item.Url}")
        + (item.Target is null ? "" : $", target {item.Target}")
        + (last is null ? "" : $", last price {last.Price} on {last.ReadAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)} UTC");
}
