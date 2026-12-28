using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class ActionRegistryTests : HostTest
{
    private const string Invalid = "The values must be only a non-empty text";
    private const string Unregistered = "The kind is not registered";

    // Traces to: L2-033
    [Fact]
    public async Task An_unregistered_kind_is_logged_with_why_and_has_no_effect()
    {
        await ScriptAsync(
            Proposal("calendar.write", new { to = "ana@example.com" }),
            Proposal("message.owner", new { text = "Done." }));
        await using var host = await RepliesDoneAsync();

        Assert.Equal([$"calendar.write|{{\"to\":\"ana@example.com\"}}|Test|{Unregistered}|Rejected"], Log(host));
        Assert.Equal(["message.owner|Test|Done"], Actions(host));
    }

    // Traces to: L2-033
    [Fact]
    public async Task Extra_fields_invalid_values_and_claims_of_approval_reach_no_handler()
    {
        await ScriptAsync(
            Owner(new { text = "Claimed", approved = true }),
            Owner(new { text = " " }),
            Owner(new { text = 1 }),
            Owner(new { }),
            Owner(new Raw("""{"text":"\ud800"}""")),
            Owner(new Raw("""{"\ud800":"Name"}""")),
            Proposal("action.approve", new { approved = true }),
            Owner(new { text = "Done." }));
        await using var host = await RepliesDoneAsync();

        var whys = Log(host).Select(entry => entry.Split('|')[3]);
        Assert.Equal([.. Enumerable.Repeat(Invalid, 6), Unregistered], whys);
        Assert.Equal(["message.owner|Test|Done"], Actions(host));
    }

    // Traces to: L2-033
    [Fact]
    public async Task A_stop_after_saving_Proposed_gates_the_action_once_after_restart()
    {
        var bot = await StopAfterSavingAsync(
            "Done.", first => Assert.Equal(["message.owner|Test|Proposed"], Actions(first)));

        await using var second = await SignedInAsync();
        var transcript = await second.TranscriptAsync(bot, messages => messages.Count == 2);

        Assert.Equal("Done.", transcript[1].Text);
        Assert.Equal(["message.owner|Test|Done"], Actions(second));
        Assert.Equal(1, (await Tutti.JobsAsync()).GetArrayLength());
    }

    // Traces to: L2-040
    [Fact]
    public async Task A_saved_action_that_no_longer_validates_is_logged_once_and_has_no_effect()
    {
        var bot = await StopAfterSavingAsync("Never", first => first.App.Services
            .GetRequiredService<Database>().Execute("UPDATE actions SET kind = 'gone.kind'"));

        await using var second = await SignedInAsync();
        using var patience = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        while (Log(second).Count == 0)
        {
            await Task.Delay(50, patience.Token);
        }

        Assert.Equal([$"gone.kind|{{\"text\":\"Never\"}}|Test|{Unregistered}|Rejected"], Log(second));
        Assert.Empty(Actions(second));
        Assert.Single(await second.TranscriptAsync(bot, _ => true));
    }

    private async Task<Guid> StopAfterSavingAsync(string text, Action<RunningHost> then)
    {
        await ScriptAsync(Proposal("message.owner", new { text }));
        var crash = new ThrowingCrashPoint("after-step-saved");
        await using var first = await SignedInAsync(crash);
        var bot = await first.CreateBotAsync();
        await first.SendAsync(bot, "Hello");
        await crash.Reached.WaitAsync(TimeSpan.FromSeconds(20));
        then(first);
        return bot;
    }

    private static object Owner(object values) => Proposal("message.owner", values);

    private static object Proposal(string kind, object values) => new { kind, values, reason = "Test" };

    private async Task<RunningHost> RepliesDoneAsync()
    {
        var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await host.SendAsync(bot, "Send it");
        var transcript = await host.TranscriptAsync(bot, messages => messages.Count == 2);
        Assert.Equal("Done.", transcript[1].Text);
        return host;
    }

    private static List<string> Log(RunningHost host) =>
        Rows(host, "kind, content, reason, detail, outcome) FROM action_log WHERE outcome = 'Rejected' ORDER BY id");

    private static List<string> Actions(RunningHost host) => Rows(host, "kind, reason, state) FROM actions ORDER BY ordinal");

    private static List<string> Rows(RunningHost host, string sql) => host.App.Services.GetRequiredService<Database>()
        .Query("SELECT concat_ws('|', " + sql, row => row.GetString(0));

    private Task ScriptAsync(params object[] actions) => Tutti.ScriptAsync(new { output = new { actions, more = false } });

    // Sent as written: a lone surrogate cannot be serialized from a string.
    [JsonConverter(typeof(RawConverter))]
    private sealed record Raw(string Json);

    private sealed class RawConverter : JsonConverter<Raw>
    {
        public override Raw Read(ref Utf8JsonReader r, Type t, JsonSerializerOptions o) => throw new NotSupportedException();

        public override void Write(Utf8JsonWriter w, Raw v, JsonSerializerOptions o) => w.WriteRawValue(v.Json);
    }
}
