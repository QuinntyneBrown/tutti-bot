using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TuttiBot.Application.Engine;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class RestartTests : HostTest
{
    private readonly CapturedLog log = new();

    // Traces to: L2-061, L2-072
    [Fact]
    [FailureRow("Host restarts")]
    public async Task With_Tutti_down_at_start_the_UI_answers_and_checks_are_retried()
    {
        await Tutti.HoldAsync();
        Guid bot;
        await using (var first = await StartAsync())
        {
            bot = await first.CreateBotAsync();
            await first.SendAsync(bot, "Before the stop");
            await Poll.UntilAsync(() => Jobs(first) is ["Accepted|Running"]);
        }

        await Tutti.StopAsync();
        await using var second = await StartAsync();

        Assert.Equal(HttpStatusCode.OK, (await second.Client.GetAsync("/api/bots")).StatusCode);
        await second.SendAsync(bot, "While Tutti is down");
        Assert.Equal(2, (await second.TranscriptAsync(bot, _ => true)).Count);
        await Poll.UntilAsync(() => second.App.Services.GetRequiredService<EngineStatus>().State == EngineState.Unreachable);

        await Tutti.ReleaseAsync();
        await Tutti.ResumeAsync();
        second.Clock.Advance(TimeSpan.FromMinutes(5));
        await second.TranscriptAsync(bot, messages => messages.Count == 4);
        Assert.Equal(2, (await Tutti.JobsAsync()).GetArrayLength());
    }

    // Traces to: L2-061
    [Fact]
    public async Task Each_unfinished_job_is_read_again_and_another_restart_changes_nothing()
    {
        await Tutti.HoldAsync();
        Guid[] bots;
        await using (var first = await StartAsync())
        {
            bots = [await first.CreateBotAsync(), await first.CreateBotAsync("Finch")];
            await first.SendAsync(bots[0], "One");
            await first.SendAsync(bots[1], "Two");
            await Poll.UntilAsync(() => Jobs(first) is ["Accepted|Running", "Accepted|Running"]);
        }

        // Both end while nobody follows them.
        await Tutti.ReleaseAsync();
        await using (var second = await StartAsync())
        {
            await second.TranscriptAsync(bots[0], messages => messages.Count == 2);
            await second.TranscriptAsync(bots[1], messages => messages.Count == 2);
            Assert.Equal(["Succeeded|Succeeded", "Succeeded|Succeeded"], Jobs(second));
        }

        await using var third = await StartAsync();
        await Task.Delay(300);
        Assert.Equal(2, (await third.TranscriptAsync(bots[0], _ => true)).Count);
        Assert.Equal(2, (await Tutti.JobsAsync()).GetArrayLength());
    }

    // Traces to: L2-061
    [Fact]
    public async Task A_row_that_cannot_be_read_is_logged_and_the_rest_go_on()
    {
        await Tutti.HoldAsync();
        Guid scout, finch;
        await using (var first = await StartAsync())
        {
            (scout, finch) = (await first.CreateBotAsync(), await first.CreateBotAsync("Finch"));
            await first.SendAsync(scout, "One");
            await Poll.UntilAsync(() => Jobs(first) is ["Accepted|Running"]);
            await first.SendAsync(finch, "Two");
            await Poll.UntilAsync(() => Jobs(first) is ["Accepted|Running", "Accepted|Running"]);
            Database(first).Execute("UPDATE wake_ups SET created_at = 'nonsense' WHERE bot_id = $bot", ("$bot", scout));
            Database(first).Execute("UPDATE engine_requests SET first_sent_at = 'nonsense' WHERE bot_id = $bot", ("$bot", scout));
        }

        await Tutti.ReleaseAsync();
        await using var second = await StartAsync();

        await second.TranscriptAsync(finch, messages => messages.Count == 2);
        Assert.Single(await second.TranscriptAsync(scout, _ => true));
        Assert.Contains("A saved row of wake_ups could not be read", log.Text);
        Assert.Contains("A saved row of engine_requests could not be read", log.Text);
    }

    private async Task<RunningHost> StartAsync()
    {
        var settings = new HostSettings { DataFolder = Folder.Path, Port = 0, PollInterval = TimeSpan.FromMilliseconds(50) };
        var host = await TestHosting.StartAsync(
            settings, Tutti.Url, Tutti.Token, replace: services => services.AddSingleton<ILoggerProvider>(log));
        await host.SignInAsync();
        return host;
    }

    private static Database Database(RunningHost host) => host.App.Services.GetRequiredService<Database>();

    private static List<string> Jobs(RunningHost host) =>
        Database(host).Query("SELECT state || '|' || job_status FROM engine_requests ORDER BY rowid", row => row.GetString(0));
}
