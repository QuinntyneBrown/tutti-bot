using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class PhotosEditTests : HostTest
{
    // Traces to: L2-039, L2-028
    [Fact]
    public async Task Photos_edit_stages_copies_sends_local_only_job_and_reports_new_files_and_changed_originals()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var watched = Directory.CreateDirectory(Path.Combine(Folder.Path, "photos")).FullName;
        var original = Path.Combine(watched, "cat.png");
        await File.WriteAllTextAsync(original, "original-bytes");
        host.App.Services.GetRequiredService<Database>().Execute(
            "INSERT INTO watched_folders (bot_id, path) VALUES ($bot, $path)", ("$bot", bot), ("$path", watched));

        await Tutti.ScriptAsync(
            new
            {
                output = new
                {
                    actions = new[]
                    {
                        new { kind = "photos.edit", values = new { files = new[] { original }, instruction = "Crop to square" }, reason = "Owner asked" },
                    },
                    more = false,
                },
            },
            new { output = "Done editing" });
        await Tutti.HoldAsync("tutti-bot photo");
        await host.SendAsync(bot, "Edit cat.png");

        await Poll.UntilAsync(async () => (await Tutti.JobsAsync()).GetArrayLength() == 2);
        var draft = (await Tutti.JobsAsync()).EnumerateArray().Select(j => j.GetProperty("draft"))
            .Single(d => d.GetProperty("title").GetString()!.Contains("tutti-bot photo"));
        Assert.True(draft.GetProperty("localOnly").GetBoolean());
        var prompt = draft.GetProperty("prompt").GetString()!;
        Assert.DoesNotContain(original, prompt);
        Assert.Contains("cat.png", prompt);

        // Extract staged directory from the prompt path line ("- <staged-path>").
        var stagedLine = prompt.Split('\n').Select(l => l.Trim()).First(l => l.StartsWith("- ", StringComparison.Ordinal) && l.EndsWith("cat.png", StringComparison.Ordinal));
        var stagedPath = stagedLine[2..].Trim();
        Assert.True(File.Exists(stagedPath));
        var editedPath = Path.Combine(Path.GetDirectoryName(stagedPath)!, "cat-edited.png");
        await File.WriteAllTextAsync(editedPath, "edited-bytes");
        await File.WriteAllTextAsync(original, "tampered-bytes");

        await Tutti.ReleaseAsync();

        await Poll.UntilAsync(() => State(host) == "Done");
        await Poll.UntilAsync(() => HostMessages(host).Any(m => m.Contains("cat-edited.png", StringComparison.Ordinal) && m.Contains("cat.png", StringComparison.Ordinal)));
        var notice = HostMessages(host).Single(m => m.Contains("cat-edited.png", StringComparison.Ordinal));
        Assert.Contains("changed", notice, StringComparison.OrdinalIgnoreCase);
    }

    // Traces to: L2-039
    [Fact]
    public async Task Photos_edit_rejects_files_outside_watched_folders()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var outside = Path.Combine(Folder.Path, "secret.png");
        await File.WriteAllTextAsync(outside, "nope");

        await Tutti.ScriptAsync(new
        {
            output = new
            {
                actions = new[]
                {
                    new { kind = "photos.edit", values = new { files = new[] { outside }, instruction = "Brighten" }, reason = "Test" },
                },
                more = false,
            },
        });
        await host.SendAsync(bot, "Edit secret.png");

        await Poll.UntilAsync(() => Rows(host, "SELECT outcome FROM action_log WHERE kind = 'photos.edit'").Contains("Rejected"));
        Assert.Equal(1, (await Tutti.JobsAsync()).GetArrayLength());
    }

    private static string State(RunningHost host) =>
        Rows(host, "SELECT state FROM actions WHERE kind = 'photos.edit' ORDER BY rowid DESC LIMIT 1").Single();

    private static List<string> HostMessages(RunningHost host) =>
        Rows(host, "SELECT text FROM messages WHERE sender = 'Host'");

    private static List<string> Rows(RunningHost host, string sql) =>
        host.App.Services.GetRequiredService<Database>().Query(sql, row => row.GetString(0));
}
