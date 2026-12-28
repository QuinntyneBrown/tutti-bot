using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class TranscriptPagingTests : HostTest
{
    // Traces to: L2-069
    [Fact]
    public async Task Pages_hold_at_most_50_messages_newest_first_and_miss_or_repeat_none()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        ChatSeeder.Fill(host.App.Services.GetRequiredService<Database>(), bot, 10_000);

        var (texts, first, more) = await PageAsync(host, bot, "?limit=5000");
        Assert.Equal(Enumerable.Range(9_951, 50).Select(n => $"message {n}"), texts);
        Assert.True(more);

        (texts, _, more) = await PageAsync(host, bot, $"?before={first}");
        Assert.Equal(Enumerable.Range(9_901, 50).Select(n => $"message {n}"), texts);
        Assert.True(more);
    }

    // Traces to: L2-069
    [Fact]
    public async Task The_oldest_page_says_that_there_are_no_more()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        ChatSeeder.Fill(host.App.Services.GetRequiredService<Database>(), bot, 51);
        var newest = await PageAsync(host, bot, "");

        var oldest = await PageAsync(host, bot, $"?before={newest.First}");

        Assert.Equal(["message 1"], oldest.Texts);
        Assert.False(oldest.More);
    }

    private static async Task<(List<string> Texts, string First, bool More)> PageAsync(RunningHost host, Guid bot, string query)
    {
        var page = await host.Client.GetFromJsonAsync<JsonElement>($"/api/bots/{bot}/messages{query}");
        var items = page.GetProperty("items").EnumerateArray().ToList();
        return ([.. items.Select(item => item.GetProperty("text").GetString()!)], items[0].GetProperty("id").GetString()!,
            page.GetProperty("more").GetBoolean());
    }
}
