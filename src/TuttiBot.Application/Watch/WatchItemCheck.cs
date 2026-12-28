using TuttiBot.Application.Changes;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Watch;

/// <summary>Reports each item that is due and moves it to its next time with the wake-up (L2-005, L2-026).</summary>
public sealed class WatchItemCheck(IWatchStore items, TimeProvider clock) : ICheck
{
    public string Name => "watch-item";

    public Task<CheckResult?> RunAsync(Bot bot, string? marker, CancellationToken cancellation)
    {
        var now = clock.GetUtcNow();
        var due = items.List(bot.Id).Where(item => item.NextCheckAt <= now).ToList();
        return Task.FromResult(due.Count == 0
            ? null
            : new CheckResult([.. due.Select(item => new DetectedChange(
                    $"The watched item {item.Id} is due for its {item.Interval.ToString().ToLowerInvariant()} check. "
                        + "To look at it on the web, propose research.run with its ID in watchItemIds.",
                    item.Untrusted ? item.Description : null, "watched item"))],
                $"{now:O}")
            {
                NextChecks = due.ToDictionary(item => item.Id, item => item.After(now)),
            });
    }
}
