using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class ResearchTimesTests : HostTest
{
    private static readonly TimeZoneInfo London = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");

    // Traces to: L2-008
    [Theory]
    // In spring 01:30 is skipped, so the time runs at 02:00 summer time. In autumn 01:30 comes twice.
    [InlineData("2027-03-27T12:00:00Z", "2027-03-28T00:59:00Z", "2027-03-28T01:01:00Z", "2027-03-28T01:45:00Z")]
    [InlineData("2027-10-30T12:00:00Z", "2027-10-31T00:29:00Z", "2027-10-31T00:31:00Z", "2027-10-31T01:45:00Z")]
    public async Task A_research_time_wakes_the_bot_once_across_a_clock_change(string set, string before, string due, string again)
    {
        await using var host = await HostTimeAsync(set);
        var bot = await host.CreateBotAsync();
        Assert.Equal(HttpStatusCode.OK, (await SetTimesAsync(host, bot, "01:30")).StatusCode);

        PassTo(host, before);
        await Task.Delay(300);
        Assert.Empty(WakeUps(host));
        PassTo(host, due);
        await Poll.UntilAsync(() => WakeUps(host).Count == 1);
        PassTo(host, again);
        await Task.Delay(300);

        Assert.Equal(["Research"], WakeUps(host));
        await Poll.UntilAsync(async () => (await Tutti.JobsAsync()).GetArrayLength() == 1);
        Assert.Contains("research time", (await Tutti.JobsAsync())[0].GetProperty("draft").GetProperty("prompt").GetString());
    }

    // Traces to: L2-008, L2-061
    [Fact]
    public async Task Times_missed_while_stopped_run_once_after_the_start()
    {
        await using (var first = await HostTimeAsync("2027-05-03T12:00:00Z"))
        {
            // One that passed before it was set is not due.
            await SetTimesAsync(first, await first.CreateBotAsync(), "08:00", "12:30", "18:00");
            await Task.Delay(300);
            Assert.Empty(WakeUps(first));
        }

        await using (var second = await HostTimeAsync("2027-05-05T19:00:00Z"))
        {
            await Poll.UntilAsync(() => WakeUps(second).Count == 1);
            await Task.Delay(300);
            Assert.Equal(["Research"], WakeUps(second));
        }

        await using var third = await HostTimeAsync("2027-05-05T19:05:00Z");
        await Task.Delay(300);
        Assert.Single(WakeUps(third));
    }

    // Traces to: L2-008
    [Fact]
    public async Task Without_research_times_nothing_wakes_the_bot()
    {
        await using var host = await HostTimeAsync("2027-05-03T12:00:00Z");
        var bot = await host.CreateBotAsync();
        await SetTimesAsync(host, bot, "13:00");
        await SetTimesAsync(host, bot);

        PassTo(host, "2027-05-04T14:00:00Z");
        await Task.Delay(300);

        Assert.Empty(WakeUps(host));
    }

    // Traces to: L2-008
    [Theory]
    [InlineData("25:00")]
    [InlineData("8 o'clock")]
    public async Task A_time_that_is_none_changes_nothing(string time)
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await SetTimesAsync(host, bot, "18:00", "08:00", "08:00");

        Assert.Equal(HttpStatusCode.BadRequest, (await SetTimesAsync(host, bot, time)).StatusCode);

        var times = await host.Client.GetFromJsonAsync<JsonElement>($"/api/bots/{bot}/research-times");
        Assert.Equal(["08:00", "18:00"], times.GetProperty("times").EnumerateArray().Select(at => at.GetString()!));
        Assert.Equal(HttpStatusCode.NotFound, (await SetTimesAsync(host, Guid.NewGuid(), "08:00")).StatusCode);
    }

    // Traces to: L2-008, L2-051
    [Fact]
    public async Task A_research_time_without_a_containment_check_sends_no_research_job_and_tells_the_owner()
    {
        await using var host = await HostTimeAsync("2027-05-03T06:59:00Z");
        var bot = await host.CreateBotAsync();
        Assert.Equal(HttpStatusCode.OK, (await SetTimesAsync(host, bot, "08:00")).StatusCode);
        await Tutti.ScriptAsync(new
        {
            output = new
            {
                actions = new[] { new { kind = "research.run", values = new { question = "Morning news?" }, reason = "Scheduled" } },
                more = false,
            },
        });

        PassTo(host, "2027-05-03T07:01:00Z");
        await Poll.UntilAsync(() => WakeUps(host).Count == 1);
        await host.TranscriptAsync(bot, messages => messages.Any(m => m.Text.Contains("is not recorded in Settings")));

        var jobs = (await Tutti.JobsAsync()).EnumerateArray().ToList();
        Assert.DoesNotContain(jobs, job => job.GetProperty("draft").GetProperty("title").GetString()!.Contains("tutti-bot research"));
        var state = host.App.Services.GetRequiredService<Database>()
            .Query("SELECT state FROM actions WHERE kind = 'research.run'", row => row.GetString(0)).Single();
        Assert.Equal("Failed", state);
    }

    private async Task<RunningHost> HostTimeAsync(string at)
    {
        var clock = new FakeTimeProvider(Time(at));
        clock.SetLocalTimeZone(London);
        var settings = new HostSettings { DataFolder = Folder.Path, Port = 0, PollInterval = TimeSpan.FromMilliseconds(50) };
        var host = await TestHosting.StartAsync(settings, Tutti.Url, Tutti.Token, clock: clock);
        await host.SignInAsync();
        return host;
    }

    private static void PassTo(RunningHost host, string at) => host.Clock.SetUtcNow(Time(at));

    private static DateTimeOffset Time(string at) => DateTimeOffset.Parse(at, System.Globalization.CultureInfo.InvariantCulture);

    private static Task<HttpResponseMessage> SetTimesAsync(RunningHost host, Guid bot, params string[] times) =>
        host.Client.PutAsJsonAsync($"/api/bots/{bot}/research-times", new { times });

    private static List<string> WakeUps(RunningHost host) => host.App.Services.GetRequiredService<Database>()
        .Query("SELECT origin FROM wake_ups ORDER BY rowid", row => row.GetString(0));
}
