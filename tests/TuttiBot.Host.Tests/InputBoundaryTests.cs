using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class InputBoundaryTests : HostTest
{
    private const string Odd = "' OR 1=1;-- \"$(echo synthetic)\" ../../a/b C:\\x %s {{1+1}} <b>bold</b> &amp; | > ;";

    // Traces to: L2-054
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_body_over_64_KiB_is_refused_and_nothing_is_stored(bool chunked)
    {
        await using var host = await SignedInAsync();

        var large = JsonSerializer.Serialize(new { name = "Scout", purpose = "Watch", ignored = new string('x', 64 * 1024) });
        await RefusedAsync(host, "/api/bots", large, HttpStatusCode.RequestEntityTooLarge, "more than can be sent", chunked);

        Assert.Empty(Rows(host, "SELECT name FROM bots"));
        var bot = await host.CreateBotAsync();
        // A message may be longer, since the owner can paste a text into it.
        await host.SendAsync(bot, new string('x', 100 * 1024));
        await RefusedAsync(
            host, $"/api/bots/{bot}/messages", JsonSerializer.Serialize(new { text = new string('x', 256 * 1024) }),
            HttpStatusCode.RequestEntityTooLarge, "more than can be sent", chunked);
        Assert.Single(Rows(host, "SELECT text FROM messages WHERE sender = 'Owner'"));
    }

    // Traces to: L2-054
    [Theory]
    [InlineData("")]
    [InlineData("{\"name\":")]
    [InlineData("[1,2]")]
    [InlineData("{\"name\":{\"a\":1},\"purpose\":\"Watch\"}")]
    [InlineData("null")]
    public async Task A_malformed_body_is_refused_and_the_next_valid_one_works(string body)
    {
        await using var host = await SignedInAsync();

        await RefusedAsync(host, "/api/bots", body, HttpStatusCode.BadRequest, "could not be read", chunked: false);

        Assert.Empty(Rows(host, "SELECT name FROM bots"));
        await host.CreateBotAsync();
        Assert.Single(Rows(host, "SELECT name FROM bots"));
    }

    // Traces to: L2-054
    [Fact]
    public async Task Path_SQL_shell_and_markup_text_stays_data()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync(Odd[..49], Odd);
        await Tutti.ScriptAsync(new { output = new { actions = new[] { new { kind = "message.owner", values = new { text = Odd }, reason = Odd } }, more = false } });

        await host.SendAsync(bot, Odd);

        var transcript = await host.TranscriptAsync(bot, messages => messages.Count == 2);
        Assert.All(transcript, message => Assert.Equal(Odd, message.Text));
        var read = await host.Client.GetFromJsonAsync<JsonElement>($"/api/bots/{bot}");
        Assert.Equal((Odd[..49], Odd), (read.GetProperty("name").GetString(), read.GetProperty("purpose").GetString()));
    }

    // Traces to: L2-054
    [Fact]
    public async Task A_failure_inside_answers_a_problem_that_holds_nothing_of_the_inside()
    {
        await using var host = await SignedInAsync();
        host.App.Services.GetRequiredService<Database>().Execute("ALTER TABLE goals RENAME TO synthetic_goals");
        var bot = await host.CreateBotAsync();

        using var response = await host.Client.GetAsync($"/api/bots/{bot}/goals");
        var said = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        AssertHoldsNoInside(said);
        await host.CreateBotAsync("Finch");
    }

    private static async Task RefusedAsync(
        RunningHost host, string path, string body, HttpStatusCode status, string reason, bool chunked)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, path)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
        request.Headers.TransferEncodingChunked = chunked;

        using var response = await host.Client.SendAsync(request);
        var said = await response.Content.ReadAsStringAsync();

        Assert.Equal(status, response.StatusCode);
        Assert.Contains(reason, JsonDocument.Parse(said).RootElement.GetProperty("detail").GetString());
        AssertHoldsNoInside(said);
    }

    private static void AssertHoldsNoInside(string said) =>
        Assert.All(["Exception", "   at ", "TuttiBot.", "SQL", "synthetic_goals", "NewBot"], inside => Assert.DoesNotContain(inside, said));

    private static List<string> Rows(RunningHost host, string sql) =>
        host.App.Services.GetRequiredService<Database>().Query(sql, row => row.GetString(0));
}
