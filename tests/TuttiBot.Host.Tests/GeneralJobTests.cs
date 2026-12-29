using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class GeneralJobTests : HostTest
{
    // Traces to: L2-052, L2-028
    [Fact]
    public async Task Job_run_asks_submits_exact_approved_prompt_local_only_and_posts_result()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        const string exactPrompt = "Prepare a synthetic summary of item A without sending anything.";
        await Tutti.ScriptAsync(
            new
            {
                output = new
                {
                    actions = new[]
                    {
                        new { kind = "job.run", values = new { title = "Summary report", prompt = exactPrompt }, reason = "Owner requested" },
                    },
                    more = false,
                },
            },
            new { output = "Synthetic summary complete." });

        await host.SendAsync(bot, "Run a general job");
        JsonElement pending = default;
        await Poll.UntilAsync(async () =>
            (pending = await host.Client.GetFromJsonAsync<JsonElement>("/api/approvals")).GetArrayLength() == 1);
        var request = pending[0];
        Assert.Equal("job.run", request.GetProperty("kind").GetString());
        Assert.Equal(1, (await Tutti.JobsAsync()).GetArrayLength());

        (await host.Client.PostAsJsonAsync(
            $"/api/approvals/{request.GetProperty("id").GetGuid()}/approve",
            new { digest = request.GetProperty("digest").GetString() })).EnsureSuccessStatusCode();

        await Poll.UntilAsync(async () => (await Tutti.JobsAsync()).GetArrayLength() == 2);
        var draft = (await Tutti.JobsAsync()).EnumerateArray().Select(j => j.GetProperty("draft"))
            .Single(d => d.GetProperty("title").GetString()!.Contains("tutti-bot general"));
        Assert.True(draft.GetProperty("localOnly").GetBoolean());
        Assert.Equal(exactPrompt, draft.GetProperty("prompt").GetString());

        await Poll.UntilAsync(() => State(host) == "Done");
        await Poll.UntilAsync(() => HostMessages(host).Any(m => m.Contains("Synthetic summary complete.", StringComparison.Ordinal)));
    }

    private static string State(RunningHost host) =>
        Rows(host, "SELECT state FROM actions WHERE kind = 'job.run' ORDER BY rowid DESC LIMIT 1").Single();

    private static List<string> HostMessages(RunningHost host) =>
        Rows(host, "SELECT text FROM messages WHERE sender = 'Host'");

    private static List<string> Rows(RunningHost host, string sql) =>
        host.App.Services.GetRequiredService<Database>().Query(sql, row => row.GetString(0));
}
