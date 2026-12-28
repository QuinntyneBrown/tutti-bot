using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class FolderSettingsTests : HostTest, IDisposable
{
    private readonly TempFolder place = new();

    // Without the links that the temporary folder of macOS lies behind.
    private string Place => RealPath.Of(place.Path)!;

    // Traces to: L2-006
    [Fact]
    public async Task A_missing_folder_or_the_data_folder_is_refused()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var (school, file) = (Directory.CreateDirectory(Path.Combine(Place, "School")).FullName, Path.Combine(Place, "note.txt"));
        await File.WriteAllTextAsync(file, "A synthetic note");
        var link = Directory.CreateSymbolicLink(Path.Combine(Place, "Link"), school).FullName;
        Assert.Equal(HttpStatusCode.OK, (await SaveAsync(host, bot, school)).StatusCode);

        var refusals = new Dictionary<string, string>
        {
            [""] = "Enter the full path of a folder.",
            ["School"] = "Enter the full path of a folder.",
            [Path.Combine(Place, "Schol")] = "No folder is at this path. Check the spelling.",
            [file] = "No folder is at this path. Check the spelling.",
            [link] = $"This path is a link. Enter where it leads: {school}",
            [Folder.Path] = "Tutti Bot keeps its own data here. Choose another folder.",
            [Path.GetDirectoryName(Folder.Path)!] = "Tutti Bot keeps its own data here. Choose another folder.",
        };
        foreach (var (path, why) in refusals)
        {
            using var saved = await SaveAsync(host, bot, school, path);
            using var asked = await host.Client.PostAsJsonAsync("/api/folders/check", new { path });
            foreach (var answer in new[] { saved, asked })
            {
                Assert.Equal(HttpStatusCode.BadRequest, answer.StatusCode);
                var errors = (await answer.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("errors");
                Assert.Equal(why, errors.GetProperty("path")[0].GetString());
            }
        }

        Assert.Equal([school], await ListAsync(host, bot));
    }

    // Traces to: L2-006
    [Fact]
    public async Task A_folder_stays_with_its_bot_after_a_restart_also_when_it_is_missing()
    {
        Guid bot;
        var (school, more) = (
            Directory.CreateDirectory(Path.Combine(Place, "School")).FullName,
            Directory.CreateDirectory(Path.Combine(Place, "More")).FullName);
        await using (var first = await SignedInAsync())
        {
            bot = await first.CreateBotAsync();
            Assert.Equal(HttpStatusCode.OK, (await SaveAsync(first, bot, school, school + Path.DirectorySeparatorChar)).StatusCode);
        }

        await using var host = await SignedInAsync();
        var other = await host.CreateBotAsync("Finch");
        Directory.Delete(school);
        Assert.Equal(HttpStatusCode.OK, (await SaveAsync(host, bot, school, more)).StatusCode);
        Assert.Equal([more, school], await ListAsync(host, bot));
        Assert.Empty(await ListAsync(host, other));

        Assert.Equal(HttpStatusCode.OK, (await SaveAsync(host, bot, more)).StatusCode);
        Assert.Equal([more], await ListAsync(host, bot));
        Assert.Equal(HttpStatusCode.NotFound, (await SaveAsync(host, Guid.NewGuid(), more)).StatusCode);
    }

    public void Dispose() => place.Dispose();

    private static Task<HttpResponseMessage> SaveAsync(RunningHost host, Guid bot, params string[] paths) =>
        host.Client.PutAsJsonAsync($"/api/bots/{bot}/folders", new { paths });

    private static async Task<List<string?>> ListAsync(RunningHost host, Guid bot) =>
        [.. (await host.Client.GetFromJsonAsync<JsonElement>($"/api/bots/{bot}/folders")).GetProperty("paths").EnumerateArray().Select(path => path.GetString())];
}
