using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class OwnerRecordsTests : HostTest
{
    // Traces to: L2-023, L2-009
    [Fact]
    public async Task A_follow_up_needs_a_bot_and_a_stale_editor_cannot_overwrite_or_delete()
    {
        await using var host = await SignedInAsync();
        const string url = "/api/records/contacts";
        var values = new { type = "contact", name = "Test %", followUpOn = "2030-05-01" };
        Assert.Equal(HttpStatusCode.BadRequest, (await host.Client.PostAsJsonAsync(url, new { values })).StatusCode);
        var bot = await host.CreateBotAsync("Pippa");
        (await host.Client.PostAsJsonAsync(url, new { values })).EnsureSuccessStatusCode();
        var page = await host.Client.GetFromJsonAsync<JsonElement>(url + "?search=%25");
        var row = Assert.Single(page.GetProperty("rows").EnumerateArray());
        Assert.Equal(bot, row.GetProperty("followUp").GetProperty("botIds")[0].GetGuid());
        var address = url + "/" + row.GetProperty("id").GetString();
        var writtenAt = row.GetProperty("writtenAt").GetString()!;
        var change = new { values = new { type = "contact", name = "New" }, writtenAt };
        host.Clock.Advance(TimeSpan.FromSeconds(1));
        (await host.Client.PutAsJsonAsync(address, change)).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Conflict, (await host.Client.PutAsJsonAsync(address, change)).StatusCode);
        var stale = address + "?writtenAt=" + Uri.EscapeDataString(writtenAt);
        Assert.Equal(HttpStatusCode.Conflict, (await host.Client.DeleteAsync(stale)).StatusCode);
        Assert.Contains("New", await host.Client.GetStringAsync(url));
    }
}
