using System.Net.Http.Json;
using System.Text.Json;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class AcknowledgementTests : HostTest
{
    // Traces to: L2-053
    [Fact]
    public async Task No_job_is_sent_before_the_statement_is_acknowledged()
    {
        Guid bot;
        await using (var host = await StartAsync())
        {
            bot = await host.CreateBotAsync();
            await host.SendAsync(bot, "Hello");
            await Poll.UntilAsync(async () => (await ReplyAsync(host, bot)).GetProperty("pending").GetBoolean());
            await Task.Delay(700); // Longer than a round of the sender.

            var reply = await ReplyAsync(host, bot);
            Assert.Equal("Setup", reply.GetProperty("reason").GetString());
            Assert.Equal("Your message is saved. No job is sent until you say in Set up that you know what leaves this computer.",
                reply.GetProperty("detail").GetString());
            Assert.Equal(0, (await Tutti.JobsAsync()).GetArrayLength());
            Assert.False(await AcknowledgedAsync(host));

            using var response = await host.Client.PostAsync("/api/settings/data/acknowledgement", null);
            response.EnsureSuccessStatusCode();
            await host.TranscriptAsync(bot, messages => messages.Count == 2);
            Assert.Equal(1, (await Tutti.JobsAsync()).GetArrayLength());
        }

        // A restart keeps it.
        await using var again = await StartAsync();
        Assert.True(await AcknowledgedAsync(again));
        await again.SendAsync(bot, "Hello again");
        await again.TranscriptAsync(bot, messages => messages.Count == 4);
    }

    // Traces to: L2-051
    [Fact]
    public async Task The_state_of_a_profile_follows_from_the_last_job_that_needed_it()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        Assert.Equal([("tutti-bot-think", "Unknown"), ("tutti-bot-research", "Off")], await ProfilesAsync(host));

        await Tutti.WaitAsync(new { reason = "missing-capabilities", message = "None has agent:tutti-bot-think.", capabilities = new[] { "agent:tutti-bot-think" } });
        await host.SendAsync(bot, "Hello");
        await Poll.UntilAsync(async () => (await ProfilesAsync(host))[0].State == "Missing");

        await Tutti.WaitAsync(null);
        await host.TranscriptAsync(bot, messages => messages.Count == 2);
        Assert.Equal("Available", (await ProfilesAsync(host))[0].State);
    }

    private async Task<RunningHost> StartAsync()
    {
        var host = await TestHosting.StartAsync(
            new HostSettings { DataFolder = Folder.Path, Port = 0, PollInterval = TimeSpan.FromMilliseconds(50) },
            Tutti.Url, Tutti.Token, acknowledged: false);
        await host.SignInAsync();
        return host;
    }

    private static async Task<JsonElement> ReplyAsync(RunningHost host, Guid bot) =>
        (await host.Client.GetFromJsonAsync<JsonElement>($"/api/bots/{bot}/messages")).GetProperty("reply");

    private static async Task<bool> AcknowledgedAsync(RunningHost host) =>
        (await host.Client.GetFromJsonAsync<JsonElement>("/api/settings/data")).GetProperty("acknowledged").GetBoolean();

    private static async Task<List<(string Name, string State)>> ProfilesAsync(RunningHost host) =>
        [.. (await host.Client.GetFromJsonAsync<JsonElement>("/api/settings/profiles")).EnumerateArray()
            .Select(profile => (profile.GetProperty("name").GetString()!, profile.GetProperty("state").GetString()!))];
}
