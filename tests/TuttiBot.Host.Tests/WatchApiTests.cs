using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class WatchApiTests : HostTest
{
    // Traces to: L2-026
    [Theory]
    [InlineData("peakstore/jacket", "Daily", "60", "url")]
    [InlineData("ftp://peakstore.example/jacket", "Daily", "", "url")]
    [InlineData("", "Sometimes", "", "interval")]
    [InlineData("", "1", "", "interval")]
    [InlineData("", "Daily", "-5", "targetPrice")]
    [InlineData("", "Daily", "0", "targetPrice")]
    [InlineData("", "Daily", "1,50", "targetPrice")]
    public async Task An_invalid_address_adds_nothing(string url, string interval, string targetPrice, string field)
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();

        using var answer = await AddAsync(host, bot, new { description = "Jacket", url, interval, targetPrice, currency = "GBP" });

        Assert.Equal(HttpStatusCode.BadRequest, answer.StatusCode);
        var errors = (await answer.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("errors");
        Assert.Equal([field], errors.EnumerateObject().Select(error => error.Name));
        Assert.Empty(await ListAsync(host, bot));
    }

    // Traces to: L2-026
    [Fact]
    public async Task An_item_is_added_and_stopping_removes_it_with_its_prices()
    {
        await using var host = await SignedInAsync();
        var (bot, other) = (await host.CreateBotAsync(), await host.CreateBotAsync("Finch"));
        using var answer = await AddAsync(host, bot, new { description = " Jacket ", url = "", interval = "Weekly", targetPrice = "60.50", currency = "EUR" });
        Assert.Equal(HttpStatusCode.Created, answer.StatusCode);
        var item = Assert.Single(await ListAsync(host, bot));
        Assert.Equal(("Jacket", 60.5m, "EUR"), (
            item.GetProperty("description").GetString(), item.GetProperty("target").GetProperty("amount").GetDecimal(),
            item.GetProperty("target").GetProperty("currency").GetString()));
        var id = item.GetProperty("id").GetGuid();
        var database = host.App.Services.GetRequiredService<Database>();
        database.Execute(
            "INSERT INTO price_readings VALUES ('p1', $bot, $item, '59', 'EUR', $now, 'https://peakstore.example')",
            ("$bot", bot), ("$item", id), ("$now", host.Clock.GetUtcNow()));

        Assert.Equal(HttpStatusCode.NotFound, (await host.Client.DeleteAsync($"/api/bots/{other}/watchlist/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await host.Client.DeleteAsync($"/api/bots/{bot}/watchlist/{id}")).StatusCode);

        Assert.Empty(await ListAsync(host, bot));
        Assert.Equal([0], database.Query("SELECT COUNT(*) FROM price_readings", row => row.GetInt32(0)));
        Assert.Equal(HttpStatusCode.NotFound, (await host.Client.DeleteAsync($"/api/bots/{bot}/watchlist/{id}")).StatusCode);
    }

    // Traces to: L2-026
    [Fact]
    public async Task A_full_watchlist_says_so()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        for (var number = 0; number < 50; number++)
        {
            (await AddAsync(host, bot, new { description = $"Item {number}", interval = "Weekly" })).EnsureSuccessStatusCode();
        }

        using var answer = await AddAsync(host, bot, new { description = "One more", interval = "Weekly" });

        Assert.Equal(HttpStatusCode.BadRequest, answer.StatusCode);
        Assert.Contains("already watches 50 items", await answer.Content.ReadAsStringAsync());
        Assert.Equal(50, (await ListAsync(host, bot)).Count);
    }

    private static Task<HttpResponseMessage> AddAsync(RunningHost host, Guid bot, object item) =>
        host.Client.PostAsJsonAsync($"/api/bots/{bot}/watchlist", item);

    private static async Task<List<JsonElement>> ListAsync(RunningHost host, Guid bot) =>
        [.. (await host.Client.GetFromJsonAsync<JsonElement>($"/api/bots/{bot}/watchlist")).EnumerateArray()];
}
