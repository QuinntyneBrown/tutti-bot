using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class MemoryEditTests : HostTest
{
    private const string Wrong = "Ana parks the car at the harbour garage";
    private const string Right = "Ana parks the car behind the bakery";

    // Traces to: L2-021
    [Fact]
    public async Task A_corrected_memory_is_recalled_with_its_new_text()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var memory = host.Remember(bot, Wrong);
        Database(host).Execute("UPDATE memories SET untrusted = 1");
        var before = Vector(host);

        using var response = await CorrectAsync(host, bot, memory, $"  {Right} ");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var saved = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal((Right, true), (saved.GetProperty("text").GetString(), saved.GetProperty("corrected").GetBoolean()));
        Assert.NotEqual(before, Vector(host));
        Assert.Equal([0L], Database(host).Query("SELECT untrusted FROM memories", row => row.GetInt64(0)));
        await host.SendAsync(bot, "Where does Ana park the car?");
        var prompt = "";
        await Poll.UntilAsync(async () => (prompt = (await Tutti.JobsAsync()).EnumerateArray()
            .Select(job => job.GetProperty("draft").GetProperty("prompt").GetString()!).FirstOrDefault("")).Length > 0);
        Assert.Contains(Right, prompt);
        Assert.DoesNotContain("harbour", prompt);
    }

    // Traces to: L2-021
    [Theory]
    [InlineData("  ", "A memory can’t be empty. To remove it, delete it instead.")]
    [InlineData(null, "A memory can’t be empty. To remove it, delete it instead.")]
    [InlineData("long", "Use at most 500 characters.")]
    public async Task A_text_that_cannot_be_kept_leaves_the_memory_unchanged(string? text, string why)
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var memory = host.Remember(bot, Wrong);

        using var response = await CorrectAsync(host, bot, memory, text == "long" ? new string('a', 501) : text);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(why, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("errors").GetProperty("text")[0].GetString());
        Assert.Equal([Wrong + "0"], Database(host).Query("SELECT text || owner_corrected FROM memories", row => row.GetString(0)));
    }

    // Traces to: L2-020, L2-021
    [Fact]
    public async Task Another_bots_memory_is_not_corrected_and_a_deletion_covers_the_earlier_text()
    {
        await using var host = await SignedInAsync();
        var (bot, other) = (await host.CreateBotAsync(), await host.CreateBotAsync("Finch"));
        var memory = host.Remember(bot, Wrong);

        Assert.Equal(HttpStatusCode.NotFound, (await CorrectAsync(host, other, memory, Right)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await CorrectAsync(host, bot, memory, Right)).StatusCode);

        Assert.Equal([Wrong], Database(host).Query("SELECT text FROM memory_versions", row => row.GetString(0)));
        Assert.Equal(HttpStatusCode.NoContent, (await host.Client.DeleteAsync($"/api/bots/{bot}/memories/{memory}")).StatusCode);
        Assert.Empty(Database(host).Query("SELECT text FROM memory_versions", row => row.GetString(0)));
    }

    private static Task<HttpResponseMessage> CorrectAsync(RunningHost host, Guid bot, Guid memory, string? text) =>
        host.Client.PutAsJsonAsync($"/api/bots/{bot}/memories/{memory}", new { text });

    private static string Vector(RunningHost host) =>
        Database(host).Query("SELECT hex(vector) FROM memories", row => row.GetString(0))[0];

    private static Database Database(RunningHost host) => host.App.Services.GetRequiredService<Database>();
}
