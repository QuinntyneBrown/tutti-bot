using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Settings;
using TuttiBot.Application.Watch;
using TuttiBot.Domain.Watch;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class WatchTests : HostTest
{
    private const string Page = "https://northlight-cameras.example/body";
    private static readonly TimeSpan Day = TimeSpan.FromDays(1);

    // Traces to: L2-026, L2-005
    [Fact]
    public async Task A_due_item_is_checked_once_and_moves_one_interval()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await AddAsync(host, bot, new { description = "Mirrorless camera body", interval = "daily" });
        // A new bot's heartbeat starts when the service first sees it, possibly after the item was added.
        await Poll.UntilAsync(() =>
        {
            host.Clock.Advance(TimeSpan.FromMinutes(1));
            return Checks(host).Count == 1;
        });
        var first = Items(host, bot).Single().NextCheckAt;

        host.Clock.Advance(first - host.Clock.GetUtcNow() - TimeSpan.FromMinutes(1));
        await Task.Delay(300);
        Assert.Single(Checks(host));

        // In steps, as the next heartbeat is counted from the end of the one before.
        await Poll.UntilAsync(() =>
        {
            host.Clock.Advance(TimeSpan.FromMinutes(1));
            return Checks(host).Count == 2;
        });
        host.Clock.Advance(TimeSpan.FromMinutes(6));
        await Task.Delay(300);

        Assert.Equal(2, Checks(host).Count);
        Assert.Equal(first + Day, Items(host, bot).Single().NextCheckAt);
    }

    // Traces to: L2-026
    [Fact]
    public async Task Missed_checks_run_once_after_a_start()
    {
        Guid bot;
        DateTimeOffset now;
        await using (var first = await SignedInAsync())
        {
            bot = await first.CreateBotAsync();
            now = first.Clock.GetUtcNow();
        }

        await using var host = await SignedInAsync();
        var item = WatchItem.Create(bot, "Camera", Page, WatchInterval.Daily, null, now - (5.5 * Day));
        Assert.True(Store(host).TryAdd(item, null, now));
        host.Clock.Advance(TimeSpan.FromMinutes(6));

        await Poll.UntilAsync(() => Checks(host).Count == 1);
        host.Clock.Advance(TimeSpan.FromMinutes(6));
        await Task.Delay(300);

        Assert.Single(Checks(host));
        Assert.Equal(item.NextCheckAt + (6 * Day), Items(host, bot).Single().NextCheckAt);
    }

    // Traces to: L2-026
    [Fact]
    public async Task A_found_price_is_a_reading_of_the_item_and_no_memory()
    {
        await using var host = await SignedInAsync();
        host.App.Services.GetRequiredService<ISettingStore>().Set(SettingKeys.ContainmentCheck, """{"cli":"claude","on":"2026-12-28"}""");
        var bot = await host.CreateBotAsync();
        var now = host.Clock.GetUtcNow() + Day;
        var (asked, other) = (WatchItem.Create(bot, "Camera", Page, WatchInterval.Weekly, new(650m, "GBP"), now), WatchItem.Create(bot, "Bag", null, WatchInterval.Weekly, null, now));
        Assert.True(Store(host).TryAdd(asked, null, now) && Store(host).TryAdd(other, null, now));
        object Finding(decimal amount, Guid item) => new { text = "A synthetic price", url = Page, price = new { amount, currency = "GBP", watchItemId = item } };
        await Tutti.ScriptAsync(
            Propose("research.run", new { question = "What does it cost?", watchItemIds = new[] { asked.Id } }),
            new { output = new { summary = "Found", findings = new[] { Finding(649.50m, asked.Id), Finding(1m, other.Id) } } });

        await host.SendAsync(bot, "How much is the camera?");
        await Poll.UntilAsync(() => Store(host).Readings(bot, 9).Count > 0);

        var reading = Assert.Single(Store(host).Readings(bot, 9));
        Assert.Equal((asked.Id, new Price(649.50m, "GBP"), Page), (reading.WatchItemId, reading.Price, reading.Source));
        Assert.InRange(host.Clock.GetUtcNow() - reading.ReadAt, TimeSpan.Zero, TimeSpan.FromMinutes(1));
        Assert.Equal([0], Database(host).Query("SELECT COUNT(*) FROM memories", row => row.GetInt32(0)));

        await host.SendAsync(bot, "And now?");
        await Poll.UntilAsync(async () => (await PromptsAsync()).Any(prompt => prompt.Contains("target 650.00 GBP, last price 649.50 GBP on ")));
    }

    // Traces to: L2-026
    [Theory]
    [InlineData("file:///etc/hosts", "daily")]
    [InlineData("https://ana:pass@shop.example", "daily")]
    [InlineData("shop.example", "daily")]
    [InlineData(Page, "sometimes")]
    public async Task An_invalid_address_or_interval_adds_nothing(string url, string interval)
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await Tutti.ScriptAsync(Propose("watchlist.add", new { description = "Camera", url, interval }));

        await host.SendAsync(bot, "Watch the camera");
        await Poll.UntilAsync(() => Database(host).Query("SELECT state FROM actions", row => row.GetString(0)) is ["Rejected"] or []
            && Database(host).Query("SELECT COUNT(*) FROM wake_ups WHERE state = 'Done'", row => row.GetInt32(0)) is [1]);

        Assert.Empty(Items(host, bot));
    }

    // Traces to: L2-009, L2-026
    [Fact]
    public async Task A_research_time_holds_no_untrusted_item_and_no_earlier_price()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var later = host.Clock.GetUtcNow() + (30 * Day);
        var item = WatchItem.Create(bot, "Camera", Page, WatchInterval.Weekly, null, later);
        Assert.True(Store(host).TryAdd(item, null, later));
        Assert.True(Store(host).TryAdd(WatchItem.Create(bot, "Text of a page", null, WatchInterval.Weekly, null, later, untrusted: true), null, later));
        Database(host).Execute(
            "INSERT INTO price_readings VALUES ($id, $bot, $item, '649', 'GBP', $at, $page)",
            ("$id", Guid.NewGuid()), ("$bot", bot), ("$item", item.Id), ("$at", host.Clock.GetUtcNow()), ("$page", Page));
        Database(host).Execute(
            "INSERT INTO research_times (bot_id, local_time, added_at) VALUES ($bot, '08:00', $now)", ("$bot", bot), ("$now", host.Clock.GetUtcNow()));

        host.Clock.Advance(Day);

        await Poll.UntilAsync(async () => (await PromptsAsync()).Any(prompt => prompt.Contains("research times")));
        var prompt = (await PromptsAsync()).Single(prompt => prompt.Contains("research times"));
        Assert.Contains($"[{item.Id}] Camera, weekly", prompt);
        Assert.DoesNotContain("Text of a page", prompt);
        Assert.DoesNotContain("649", prompt);
    }

    private static object Propose(string kind, object values) =>
        new { output = new { actions = new[] { new { kind, values, reason = "Test" } }, more = false } };

    private async Task AddAsync(RunningHost host, Guid bot, object values)
    {
        await Tutti.ScriptAsync(Propose("watchlist.add", values));
        await host.SendAsync(bot, "Watch it");
        await Poll.UntilAsync(() => Items(host, bot).Count == 1);
    }

    private async Task<List<string>> PromptsAsync() =>
        [.. (await Tutti.JobsAsync()).EnumerateArray().Select(job => job.GetProperty("draft").GetProperty("prompt").GetString()!)];

    private static List<string> Checks(RunningHost host) =>
        Database(host).Query("SELECT changes FROM wake_ups WHERE changes LIKE '%is due for its%'", row => row.GetString(0));

    private static IReadOnlyList<WatchItem> Items(RunningHost host, Guid bot) => Store(host).List(bot);

    private static IWatchStore Store(RunningHost host) => host.App.Services.GetRequiredService<IWatchStore>();

    private static Database Database(RunningHost host) => host.App.Services.GetRequiredService<Database>();
}
