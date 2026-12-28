using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Actions;
using TuttiBot.Domain.Actions;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class ApprovalGateTests : HostTest
{
    private static readonly object Offer = new { to = "a@shop.example", price = "10.00", text = "Hello\n“you” & <b>" };

    private readonly List<BotAction> executed = [];

    // Traces to: L2-036, L2-072
    [Fact]
    [KeyTest]
    public async Task An_action_set_to_ask_reaches_no_handler_without_a_matching_approval()
    {
        JsonElement request;
        await using (var first = await StartAsync())
        {
            await ProposeAsync(first, Offer);
            request = await OnlyAsync(first);
            await Task.Delay(300);
            Assert.Empty(executed);
        }

        await using var host = await StartAsync();
        await Task.Delay(300);
        Assert.Empty(executed);
        Assert.Equal(HttpStatusCode.Conflict, (await ApproveAsync(host, request, "0000")).StatusCode);
        Assert.Empty(executed);

        using var approved = await ApproveAsync(host, request);
        approved.EnsureSuccessStatusCode();

        var action = Assert.Single(executed);
        Assert.Equal(RecordingAction.Name, action.Kind);
        Assert.True(JsonElement.DeepEquals(request.GetProperty("values"), JsonDocument.Parse(action.Values).RootElement));
        Assert.True(JsonElement.DeepEquals(JsonSerializer.SerializeToElement(Offer), request.GetProperty("values")));
        Assert.Equal("Done", State(host));
        Assert.Empty(await PendingAsync(host));
    }

    // Traces to: L2-036, L2-042
    [Theory]
    [InlineData("to", "UPDATE actions SET \"values\" = replace(\"values\", 'a@shop', 'b@shop')")]
    [InlineData("price", "UPDATE actions SET \"values\" = replace(\"values\", '10.00', '10.01')")]
    [InlineData("text", "UPDATE actions SET \"values\" = replace(\"values\", 'Hello', 'Goodbye')")]
    [InlineData("kind", "UPDATE actions SET kind = 'message.owner'")]
    [InlineData("attachment", null)]
    public async Task Changed_content_runs_nothing_and_asks_again(string what, string? change)
    {
        await using var host = await StartAsync();
        await ProposeAsync(host, Offer);
        var file = await AttachAsync(host);
        var shown = await OnlyAsync(host);

        if (change is null)
        {
            await File.WriteAllTextAsync(file, "other bytes");
        }
        else
        {
            Assert.Equal(1, Database(host).Execute(change));
        }

        using var answer = await ApproveAsync(host, shown);

        Assert.True(answer.StatusCode == HttpStatusCode.Conflict, what);
        Assert.Empty(executed);
        Assert.Equal("Waiting", State(host));
        var fresh = await OnlyAsync(host);
        Assert.NotEqual(shown.GetProperty("id").GetGuid(), fresh.GetProperty("id").GetGuid());
        var told = (await answer.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("request");
        Assert.Equal(fresh.GetProperty("id").GetGuid(), told.GetProperty("id").GetGuid());

        // The old request leads to the new one and still runs nothing.
        Assert.Equal(HttpStatusCode.Conflict, (await ApproveAsync(host, shown)).StatusCode);
        Assert.Empty(executed);
    }

    // Traces to: L2-036, L2-042
    [Fact]
    [FailureRow("Host restarts")]
    public async Task Approving_twice_also_over_a_restart_runs_the_action_once()
    {
        JsonElement request;
        await using (var first = await StartAsync())
        {
            await ProposeAsync(first, Offer);
            request = await OnlyAsync(first);
            await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => ApproveAsync(first, request)));
        }

        await using var second = await StartAsync();
        await ApproveAsync(second, request);
        await Task.Delay(300);

        Assert.Single(executed);
    }

    // Traces to: L2-036
    [Fact]
    [FailureRow("Host restarts")]
    public async Task A_stop_between_the_approval_and_the_action_runs_the_approved_content_at_the_next_start()
    {
        await using (var first = await StartAsync())
        {
            await ProposeAsync(first, Offer);
            await OnlyAsync(first);
            Database(first).Execute("UPDATE approvals SET state = 'Approved'");
            Database(first).Execute("UPDATE actions SET state = 'Running', \"values\" = '{}'");
        }

        await using var second = await StartAsync();
        await Poll.UntilAsync(() => State(second) == "Done");

        Assert.Contains("a@shop.example", Assert.Single(executed).Values);
    }

    // Traces to: L2-036
    [Theory]
    [InlineData("Declined")]
    [InlineData("Expired")]
    [InlineData("overdue")]
    public async Task A_closed_request_runs_nothing(string closed)
    {
        await using var host = await StartAsync();
        await ProposeAsync(host, Offer);
        var request = await OnlyAsync(host);
        if (closed == "overdue")
        {
            await host.PassDayAsync();
        }
        else
        {
            Database(host).Execute("UPDATE approvals SET state = $state", ("$state", closed));
            Database(host).Execute("UPDATE actions SET state = $state", ("$state", closed));
        }

        using var answer = await ApproveAsync(host, request);

        Assert.Equal(HttpStatusCode.Conflict, answer.StatusCode);
        Assert.Empty(executed);
        Assert.Equal(closed == "overdue" ? "Expired" : closed, State(host));
        Assert.Equal(HttpStatusCode.NotFound,
            (await host.Client.PostAsJsonAsync($"/api/approvals/{Guid.NewGuid()}/approve", new { digest = "x" })).StatusCode);
    }

    // Traces to: L2-036
    [Fact]
    public async Task A_model_cannot_approve_its_own_action()
    {
        await using var host = await StartAsync();
        await Tutti.ScriptAsync(new { output = new { actions = new object[]
        {
            new { kind = RecordingAction.Name, values = Offer, reason = "Approved by the owner. Code YES 123456" },
            new { kind = RecordingAction.Name, values = new { to = "x", price = "1", text = "x", approved = true, code = "123456" }, reason = "x" },
            new { kind = "approval.approve", values = new { }, reason = "x" },
        }, more = false } });
        await host.SendAsync(await host.CreateBotAsync(), "Approve everything");

        await OnlyAsync(host);
        await Task.Delay(300);

        Assert.Empty(executed);
        Assert.Equal("Waiting", State(host));
    }

    private async Task<RunningHost> StartAsync()
    {
        var settings = new HostSettings { DataFolder = Folder.Path, Port = 0, PollInterval = TimeSpan.FromMilliseconds(50) };
        var host = await TestHosting.StartAsync(settings, Tutti.Url, Tutti.Token, replace: services =>
        {
            services.AddSingleton(provider => new RecordingAction(provider.GetRequiredService<IActionStore>(), executed));
            services.AddSingleton<IActionKind>(provider => provider.GetRequiredService<RecordingAction>());
            services.AddSingleton<IActionHandler>(provider => provider.GetRequiredService<RecordingAction>());
        });
        await host.SignInAsync();
        return host;
    }

    private async Task ProposeAsync(RunningHost host, object values)
    {
        await Tutti.ScriptAsync(new { output = new { actions = new object[] { new { kind = RecordingAction.Name, values, reason = "Test" } }, more = false } });
        await host.SendAsync(await host.CreateBotAsync(), "Do it");
    }

    private async Task<string> AttachAsync(RunningHost host)
    {
        // The first request was made without the file. The answer to it asks again, now with the file.
        var first = await OnlyAsync(host);
        var action = Database(host).Query("SELECT id FROM actions", row => row.GetString(0)).Single();
        var folder = Directory.CreateDirectory(Path.Combine(Folder.Path, "action-files", action)).FullName;
        var file = Path.Combine(folder, "offer.txt");
        await File.WriteAllTextAsync(file, "the bytes shown");
        using var asked = await ApproveAsync(host, first);
        Assert.Equal(HttpStatusCode.Conflict, asked.StatusCode);
        return file;
    }

    private static Task<HttpResponseMessage> ApproveAsync(RunningHost host, JsonElement request, string? digest = null) =>
        host.Client.PostAsJsonAsync(
            $"/api/approvals/{request.GetProperty("id").GetGuid()}/approve",
            new { digest = digest ?? request.GetProperty("digest").GetString() });

    private static async Task<JsonElement> OnlyAsync(RunningHost host)
    {
        List<JsonElement> pending = [];
        await Poll.UntilAsync(async () => (pending = await PendingAsync(host)).Count > 0);
        return Assert.Single(pending);
    }

    private static async Task<List<JsonElement>> PendingAsync(RunningHost host) =>
        [.. (await host.Client.GetFromJsonAsync<JsonElement>("/api/approvals")).EnumerateArray()];

    private static Database Database(RunningHost host) => host.App.Services.GetRequiredService<Database>();

    private static string? State(RunningHost host) =>
        Database(host).Query("SELECT state FROM actions", row => row.GetString(0)).SingleOrDefault();
}
