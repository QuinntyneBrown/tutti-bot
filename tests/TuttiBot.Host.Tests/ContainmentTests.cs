using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Research;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

/// <summary>Research waits for the owner's own check of the research profile.</summary>
public sealed class ContainmentTests : HostTest
{
    private static readonly object Question = new
    {
        output = new
        {
            actions = new[] { new { kind = "research.run", values = new { question = "What does it cost?" }, reason = "Test" } },
            more = false,
        },
    };

    // Traces to: L2-051
    [Fact]
    public async Task No_research_job_is_sent_until_the_check_is_recorded()
    {
        await Tutti.ScriptAsync(Question, Question);
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();

        await host.SendAsync(bot, "Find a synthetic price");
        var transcript = await host.TranscriptAsync(bot, messages => messages.Count == 2);
        Assert.Contains("is not recorded in Settings", transcript[1].Text);
        Assert.Equal(0, await ResearchJobsAsync());
        Assert.Equal("Off", (await ResearchAsync(host)).State);

        Assert.Equal(HttpStatusCode.NoContent, (await RecordAsync(host)).StatusCode);
        Assert.Equal(("On", "Claude Code"), await ResearchAsync(host));
        await host.SendAsync(bot, "Find it again");
        await Poll.UntilAsync(async () => await ResearchJobsAsync() == 1);
    }

    // Traces to: L2-051
    [Theory]
    [InlineData("Claude Code", false)]
    [InlineData("Another CLI", true)]
    public async Task Fewer_than_four_checks_or_an_unknown_CLI_record_nothing(string cli, bool toolsUnavailable)
    {
        await using var host = await SignedInAsync();

        Assert.Equal(HttpStatusCode.BadRequest, (await RecordAsync(host, cli, toolsUnavailable)).StatusCode);

        Assert.Equal("Off", (await ResearchAsync(host)).State);
    }

    // Traces to: L2-051
    [Fact]
    public async Task The_record_outlives_a_restart_but_not_another_Tutti()
    {
        await using (var first = await SignedInAsync())
        {
            await RecordAsync(first);
        }

        await using var host = await SignedInAsync();
        var connection = host.App.Services.GetRequiredService<EngineConnection>();
        await connection.ConnectAsync(connection.Address!, Tutti.Token, CancellationToken.None);
        Assert.Equal("On", (await ResearchAsync(host)).State);

        await using var other = await TuttiDoubleProcess.StartAsync();
        await connection.ConnectAsync(other.Url.ToString(), other.Token, CancellationToken.None);
        Assert.Equal("Off", (await ResearchAsync(host)).State);
        Assert.False(host.App.Services.GetRequiredService<ContainmentRecord>().Passed);
    }

    private static Task<HttpResponseMessage> RecordAsync(RunningHost host, string cli = "Claude Code", bool toolsUnavailable = true) =>
        host.Client.PostAsJsonAsync("/api/settings/containment", new { cli, shellFails = true, filesFail = true, toolsUnavailable, outputWritten = true });

    private static async Task<(string State, string? Cli)> ResearchAsync(RunningHost host)
    {
        var profiles = await host.Client.GetFromJsonAsync<System.Text.Json.JsonElement>("/api/settings/profiles");
        return (profiles[1].GetProperty("state").GetString()!, profiles[1].GetProperty("checkedCli").GetString());
    }

    private async Task<int> ResearchJobsAsync() => (await Tutti.JobsAsync()).EnumerateArray().Count(job =>
        job.GetProperty("draft").GetProperty("title").GetString()!.Contains("tutti-bot research"));
}
