using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Domain.Actions;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

/// <summary>What changes between the owner's reading and the run. <see cref="ApprovalGateTests"/> changes each field.</summary>
public sealed class ChangedContentTests : HostTest
{
    private readonly List<BotAction> executed = [];

    // Traces to: L2-036
    [Fact]
    public async Task A_changed_attachment_supersedes_the_request()
    {
        JsonElement fresh;
        await using (var first = await StartAsync())
        {
            var (shown, file) = await AskAsync(first);
            await File.WriteAllTextAsync(file, "other bytes");

            Assert.Equal(HttpStatusCode.Conflict, await ApproveAsync(first, shown));

            Assert.Equal(["Superseded", "Pending"], Rows(first, "SELECT state FROM approvals ORDER BY rowid DESC LIMIT 2").Reverse<string>());
            fresh = await OnlyAsync(first);
            Assert.NotEqual(Sha(shown), Sha(fresh));
        }

        // A stop right after it leaves the one new request.
        await using var second = await StartAsync();
        Assert.Equal(fresh.GetProperty("id").GetString(), (await OnlyAsync(second)).GetProperty("id").GetString());
        Assert.Empty(executed);
        Assert.Equal(HttpStatusCode.OK, await ApproveAsync(second, fresh));
        Assert.Single(executed);
    }

    // Traces to: L2-036
    [Fact]
    [FailureRow("Host restarts")]
    public async Task An_attachment_that_changes_between_the_approval_and_the_run_asks_again()
    {
        JsonElement shown;
        await using (var first = await StartAsync())
        {
            (shown, var file) = await AskAsync(first);
            // The host stopped after the approval was saved and before the action ran.
            var database = first.App.Services.GetRequiredService<Database>();
            database.Execute("UPDATE approvals SET state = 'Approved' WHERE state = 'Pending'");
            database.Execute("UPDATE actions SET state = 'Running'");
            await File.WriteAllTextAsync(file, "other bytes");
        }

        await using var second = await StartAsync();
        var fresh = await OnlyAsync(second);

        Assert.Empty(executed);
        Assert.NotEqual(Sha(shown), Sha(fresh));
        Assert.Equal(["Failed", "Waiting"], Rows(second, "SELECT state FROM actions ORDER BY rowid"));
        Assert.Equal(HttpStatusCode.Conflict, await ApproveAsync(second, shown));
        Assert.Equal(HttpStatusCode.OK, await ApproveAsync(second, fresh));
        Assert.Contains("a@shop.example", Assert.Single(executed).Values);
    }

    private async Task<RunningHost> StartAsync()
    {
        var settings = new HostSettings { DataFolder = Folder.Path, Port = 0, PollInterval = TimeSpan.FromMilliseconds(50) };
        var host = await TestHosting.StartAsync(settings, Tutti.Url, Tutti.Token, replace: services =>
            services.AddRecordingAction(RecordingAction.Unlisted, executed, RecordingAction.Offer));
        await host.SignInAsync();
        return host;
    }

    /// <summary>A request that shows a file, and that file.</summary>
    private async Task<(JsonElement Request, string File)> AskAsync(RunningHost host)
    {
        await Tutti.ScriptAsync(new { output = new { actions = new object[]
        {
            new { kind = RecordingAction.Unlisted, values = new { to = "a@shop.example", price = "10.00", text = "Hello" }, reason = "Test" },
        }, more = false } });
        await host.SendAsync(await host.CreateBotAsync(), "Do it");
        var without = await OnlyAsync(host);
        var folder = Directory.CreateDirectory(Path.Combine(Folder.Path, "action-files", Rows(host, "SELECT id FROM actions").Single()));
        var file = Path.Combine(folder.FullName, "offer.txt");
        await File.WriteAllTextAsync(file, "the bytes shown");
        Assert.Equal(HttpStatusCode.Conflict, await ApproveAsync(host, without));
        return (await OnlyAsync(host), file);
    }

    private static string? Sha(JsonElement request) => request.GetProperty("digest").GetString();

    private static async Task<HttpStatusCode> ApproveAsync(RunningHost host, JsonElement request)
    {
        using var answer = await host.Client.PostAsJsonAsync(
            $"/api/approvals/{request.GetProperty("id").GetGuid()}/approve", new { digest = Sha(request) });
        return answer.StatusCode;
    }

    private static async Task<JsonElement> OnlyAsync(RunningHost host)
    {
        JsonElement pending = default;
        await Poll.UntilAsync(async () =>
            (pending = await host.Client.GetFromJsonAsync<JsonElement>("/api/approvals")).GetArrayLength() > 0);
        return Assert.Single(pending.EnumerateArray());
    }

    private static List<string> Rows(RunningHost host, string sql) =>
        host.App.Services.GetRequiredService<Database>().Query(sql, row => row.GetString(0));
}
