using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class MemoryListTests : HostTest
{
    // Traces to: L2-020
    [Fact]
    public async Task Another_bots_memory_id_answers_404()
    {
        await using var host = await SignedInAsync();
        var (scout, finch) = (await host.CreateBotAsync(), await host.CreateBotAsync("Finch"));
        var (own, others) = (host.Remember(scout, "Tea at four"), host.Remember(finch, "Coffee at ten"));

        Assert.Equal("Tea at four", (await host.Client.GetFromJsonAsync<JsonElement>($"/api/bots/{scout}/memories/{own}")).GetProperty("text").GetString());
        Assert.Equal(HttpStatusCode.NotFound, (await host.Client.GetAsync($"/api/bots/{scout}/memories/{others}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await host.Client.DeleteAsync($"/api/bots/{scout}/memories/{others}")).StatusCode);
        Assert.Equal(["Tea at four"], Texts(await PageAsync(host, scout)));
        Assert.Equal(["Coffee at ten"], Texts(await PageAsync(host, finch)));
        Assert.Equal(HttpStatusCode.NotFound, (await host.Client.GetAsync($"/api/bots/{Guid.NewGuid()}/memories")).StatusCode);
    }

    // Traces to: L2-021
    [Fact]
    public async Task Memories_come_50_at_a_time_and_the_last_changed_first()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        for (var number = 1; number <= 51; number++)
        {
            host.Remember(bot, $"Memory {number}");
        }

        var (first, second, past) = (await PageAsync(host, bot), await PageAsync(host, bot, 2), await PageAsync(host, bot, 9));

        Assert.Equal((50, 51, 1), (first.GetProperty("items").GetArrayLength(), first.GetProperty("total").GetInt32(), first.GetProperty("page").GetInt32()));
        Assert.Equal("Memory 51", Texts(first)[0]);
        Assert.Equal(["Memory 1"], Texts(second));
        Assert.Equal(2, past.GetProperty("page").GetInt32());
    }

    // Traces to: L2-021
    [Fact]
    public async Task Each_memory_says_what_it_was_learned_from()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var (own, phone, reply) = (Message(host, bot, "Owner", "Ui"), Message(host, bot, "Owner", "WhatsApp"), Message(host, bot, "Bot", "Ui"));
        host.Remember(bot, "Gone");
        host.Remember(bot, "Both", own, reply);
        host.Remember(bot, "Reply", reply);
        host.Remember(bot, "Phone", phone);
        host.Remember(bot, "Own", own);

        var items = (await PageAsync(host, bot)).GetProperty("items").EnumerateArray()
            .Select(item => $"{item.GetProperty("text")} {item.GetProperty("origin")} {item.GetProperty("type")} {item.GetProperty("corrected")}");

        Assert.Equal(["Own Message Fact False", "Phone WhatsApp Fact False", "Reply Chat Fact False", "Both Chat Fact False", "Gone Unknown Fact False"], items);
    }

    private static Guid Message(RunningHost host, Guid bot, string sender, string channel)
    {
        var id = Guid.NewGuid();
        var database = host.App.Services.GetRequiredService<Database>();
        database.Execute(
            "INSERT INTO conversations (id, bot_id, quiet_since) VALUES ($id, $bot, $now) ON CONFLICT DO NOTHING",
            ("$id", Guid.NewGuid()), ("$bot", bot), ("$now", host.Clock.GetUtcNow()));
        database.Execute(
            "INSERT INTO messages (id, bot_id, conversation_id, sender, channel, text, at) "
            + "VALUES ($id, $bot, (SELECT id FROM conversations WHERE bot_id = $bot), $sender, $channel, 'Synthetic', $now)",
            ("$id", id), ("$bot", bot), ("$sender", sender), ("$channel", channel), ("$now", host.Clock.GetUtcNow()));
        return id;
    }

    private static List<string?> Texts(JsonElement page) =>
        [.. page.GetProperty("items").EnumerateArray().Select(item => item.GetProperty("text").GetString())];

    private static Task<JsonElement> PageAsync(RunningHost host, Guid bot, int page = 1) =>
        host.Client.GetFromJsonAsync<JsonElement>($"/api/bots/{bot}/memories?page={page}");
}
