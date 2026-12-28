using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Engine;
using TuttiBot.Domain.Engine;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class ProgressTests : HostTest
{
    // Traces to: L2-014
    [Fact]
    public async Task Hows_it_going_lists_each_job_and_its_state_without_a_model_call()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        Action(host, bot, "email.send", """{"subject":"Renewal"}""", "Waiting");
        Action(host, bot, "records.write", "{}", "Done", host.Clock.GetUtcNow());
        Action(host, bot, "photos.edit", "{}", "Failed", host.Clock.GetUtcNow());
        Action(host, bot, "job.run", "{}", "Done", host.Clock.GetUtcNow() - TimeSpan.FromHours(25));
        await Tutti.HoldAsync();
        Research(host, bot, "First?");
        await Poll.UntilAsync(async () => Items(await AskAsync(host, bot)).Contains("Research: First?|Running|Running for less than a minute"));
        await Tutti.WaitAsync(new { reason = "no-computer", message = "Waiting for a free slot on this computer" });
        Research(host, bot, "Second?");
        await Poll.UntilAsync(async () => Items(await AskAsync(host, bot)).Any(item => item.EndsWith("this computer")));
        host.Clock.Advance(TimeSpan.FromMinutes(4));
        var jobs = (await Tutti.JobsAsync()).GetArrayLength();

        await host.SendAsync(bot, "HOWS IT GOING");

        var asked = await PageAsync(host, bot);
        Assert.Equal("Owner", asked[^2].GetProperty("sender").GetString());
        var answer = asked[^1];
        Assert.Equal("Host", answer.GetProperty("sender").GetString());
        var items = Items(answer);
        Assert.StartsWith("Research: First?|Running|Running for ", items[0]);
        Assert.Equal(
            [
                "Research: Second?|Queued|Waiting for a free slot on this computer",
                "Send an email: Renewal|Waiting|Waiting for your approval",
            ],
            items[1..3]);
        Assert.StartsWith("Write a record|Done|Done ", items[3]);
        Assert.StartsWith("Edit photos|Failed|Failed ", items[4]);
        Assert.Equal(5, items.Length);
        Assert.Contains("• Send an email: Renewal: Waiting for your approval", answer.GetProperty("text").GetString());
        Assert.False(answer.GetProperty("progress").GetProperty("tuttiStopped").GetBoolean());

        await Task.Delay(200);
        Assert.Equal(jobs, (await Tutti.JobsAsync()).GetArrayLength());
        Assert.Equal(JsonValueKind.Null, await ReasonAsync(host, bot));
    }

    // Traces to: L2-014
    [Fact]
    public async Task With_Tutti_stopped_the_answer_says_when_the_states_were_read_and_later_shows_the_current_ones()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await Tutti.HoldAsync();
        Research(host, bot, "First?");
        await Poll.UntilAsync(async () => Items(await AskAsync(host, bot)).Single().Contains("|Running|"));

        await Tutti.StopAsync();
        await Poll.UntilAsync(async () => Progress(await AskAsync(host, bot)).GetProperty("tuttiStopped").GetBoolean());
        host.Clock.Advance(TimeSpan.FromHours(1));
        var stopped = await AskAsync(host, bot);

        // An hour passed, but the job is known to run only up to when Tutti was read.
        Assert.Equal(["Research: First?|Running|Running for less than a minute"], Items(stopped));
        var age = host.Clock.GetUtcNow() - Progress(stopped).GetProperty("readAt").GetDateTimeOffset();
        Assert.InRange(age, TimeSpan.FromMinutes(59), TimeSpan.FromMinutes(62));
        Assert.Contains("Tutti isn’t answering. Last read ", stopped.GetProperty("text").GetString());

        await Tutti.ReleaseAsync();
        await Tutti.ScriptAsync();
        await Tutti.ResumeAsync();
        await Poll.UntilAsync(async () => !Items(await AskAsync(host, bot)).Single(item => item.StartsWith("Research: ", StringComparison.Ordinal)).Contains("|Running|"));
        // The job's callback can end it before Tutti is next read.
        await Poll.UntilAsync(async () => !Progress(await AskAsync(host, bot)).GetProperty("tuttiStopped").GetBoolean());
    }

    // Traces to: L2-012, L2-014
    [Fact]
    public async Task A_bot_at_its_daily_limit_still_answers()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        host.App.Services.GetRequiredService<Database>().Execute("UPDATE bots SET daily_calls = 1");
        await host.SendAsync(bot, "First");
        await host.TranscriptAsync(bot, messages => messages.Count == 2);

        await host.SendAsync(bot, "How's it going?");

        var transcript = await host.TranscriptAsync(bot, messages => messages.Count == 4);
        Assert.Equal("Nothing is running or waiting, and nothing ended in the last 24 hours.", transcript[3].Text);
        Assert.Equal(1, (await Tutti.JobsAsync()).GetArrayLength());
        using var unknown = await host.Client.PostAsync($"/api/bots/{Guid.NewGuid()}/progress", null);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    private static void Research(RunningHost host, Guid bot, string question)
    {
        var action = Action(host, bot, "research.run", JsonSerializer.Serialize(new { question }), "Running");
        host.App.Services.GetRequiredService<IEngineRequestStore>().Add(new JobFactory().Draft(
            new JobSpec(bot, RequestPurpose.Research, question) { ActionId = action }));
    }

    private static Guid Action(RunningHost host, Guid bot, string kind, string values, string state, DateTimeOffset? ended = null)
    {
        var id = Guid.NewGuid();
        host.App.Services.GetRequiredService<Database>().Execute(
            "INSERT INTO actions (id, bot_id, wake_up_id, step, ordinal, kind, \"values\", reason, state, ended_at) "
            + "VALUES ($id, $bot, $id, 1, 1, $kind, $values, '', $state, $ended)",
            ("$id", id), ("$bot", bot), ("$kind", kind), ("$values", values), ("$state", state), ("$ended", ended));
        return id;
    }

    private static async Task<JsonElement> AskAsync(RunningHost host, Guid bot)
    {
        using var response = await host.Client.PostAsync($"/api/bots/{bot}/progress", null);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    private static JsonElement Progress(JsonElement answer) => answer.GetProperty("progress");

    private static string[] Items(JsonElement answer) => [.. Progress(answer).GetProperty("items").EnumerateArray().Select(item =>
        $"{item.GetProperty("title").GetString()}|{item.GetProperty("state").GetString()}|{item.GetProperty("detail").GetString()}")];

    private static async Task<JsonElement[]> PageAsync(RunningHost host, Guid bot) =>
        [.. (await host.Client.GetFromJsonAsync<JsonElement>($"/api/bots/{bot}/messages")).GetProperty("items").EnumerateArray()];

    private static async Task<JsonValueKind> ReasonAsync(RunningHost host, Guid bot) =>
        (await host.Client.GetFromJsonAsync<JsonElement>($"/api/bots/{bot}/messages")).GetProperty("reply").GetProperty("reason").ValueKind;
}
