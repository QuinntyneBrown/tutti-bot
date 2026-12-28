using System.Runtime.InteropServices;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Goals;
using TuttiBot.Application.Memory;
using TuttiBot.Domain.Goals;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class MemoryIsolationTests : HostTest
{
    // Traces to: L2-019, L2-020, L2-072
    [Fact]
    [KeyTest]
    public async Task One_bot_cannot_recall_another_bots_memories()
    {
        var folder = Folder.Path;
        Guid mine, other;
        await using (var host = await SignedInAsync())
        {
            (mine, other) = (await host.CreateBotAsync(), await host.CreateBotAsync("Finch"));
            Remember(host, mine, "Ana parks the car in Porto");
            Remember(host, other, "Ana parks the car in Faro");
            AddGoal(host, other, "Sell the car in Faro");

            var asked = await AskAsync(host, mine, "Where does Ana park the car?");
            Assert.Contains("## What you remember about this\n- Ana parks the car in Porto\n", asked);
            Assert.DoesNotContain("Faro", asked);
        }

        // The same after a restart, also for a bot that remembers nothing.
        await using var again = await SignedInAsync();
        var prompt = await AskAsync(again, mine, "And where does Ana park the car now?");
        Assert.Contains("- Ana parks the car in Porto\n", prompt);
        Assert.DoesNotContain("in Faro", prompt);
        var none = await AskAsync(again, await again.CreateBotAsync("Wren"), "Tell me where Ana parks the car");
        Assert.DoesNotContain("What you remember", none);
        Assert.DoesNotContain("Porto", none);
    }

    // Traces to: L2-019
    [Fact]
    public async Task At_most_eight_memories_are_recalled_best_first_and_none_below_the_floor()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        Enumerable.Range(1, 9).ToList().ForEach(at => Remember(host, bot, $"Ana parks near plaza{at} on sunny weekdays"));
        Remember(host, bot, "Ana parks the car");
        Remember(host, bot, "Unrelated synthetic sentence");

        var prompt = await AskAsync(host, bot, "ana parks the car");

        var recalled = prompt.Split('\n').Where(line => line.StartsWith("- Ana parks", StringComparison.Ordinal)).ToList();
        Assert.Equal(RecallService.MostRecalled, recalled.Count);
        Assert.Equal("- Ana parks the car", recalled[0]);
        Assert.DoesNotContain("Unrelated synthetic", prompt);
    }

    // Traces to: L2-020
    [Fact]
    public async Task An_answer_that_names_another_bots_records_reads_and_changes_nothing_of_it()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var other = await host.CreateBotAsync("Finch");
        var goal = AddGoal(host, other, "Sell the car in Faro");
        var memory = Remember(host, other, "Ana parks the car in Faro");
        await Tutti.ScriptAsync(new
        {
            output = new
            {
                summary = "s",
                more = true,
                actions = new object[]
                {
                    new { kind = "goal.progress", values = new { goalId = goal.ToString(), note = "Sold", botId = other }, reason = "r" },
                    new { kind = "message.owner", values = new { text = $"{other} {memory}" }, reason = "r" },
                },
            },
        });

        await host.SendAsync(bot, "Where does Ana park the car?");
        await Poll.UntilAsync(() => Rows(host, "SELECT id FROM wake_ups WHERE state <> 'Done'").Count == 0);

        Assert.All((await Tutti.JobsAsync()).EnumerateArray(), job =>
            Assert.DoesNotContain("Faro", job.GetProperty("draft").GetProperty("prompt").GetString()));
        Assert.Empty(Rows(host, "SELECT text FROM goal_notes"));
        Assert.Equal(["Ana parks the car in Faro"], Rows(host, "SELECT text FROM memories"));
    }

    /// <summary>Sends a message and gives the prompt that the model received for it.</summary>
    private async Task<string> AskAsync(RunningHost host, Guid bot, string text)
    {
        await host.SendAsync(bot, text);
        string? prompt = null;
        await Poll.UntilAsync(async () => (prompt = (await Tutti.JobsAsync()).EnumerateArray()
            .Select(job => job.GetProperty("draft").GetProperty("prompt").GetString()!)
            .FirstOrDefault(prompt => prompt.Contains(text, StringComparison.Ordinal))) is not null);
        return prompt!;
    }

    private static Guid AddGoal(RunningHost host, Guid bot, string title) =>
        host.App.Services.GetRequiredService<GoalService>().Add(bot, title, null, GoalStatus.Active, null)!.Id;

    private static Guid Remember(RunningHost host, Guid bot, string text)
    {
        var id = Guid.NewGuid();
        var model = host.App.Services.GetRequiredService<IEmbeddingModel>();
        host.App.Services.GetRequiredService<Database>().Execute(
            "INSERT INTO memories (id, bot_id, type, text, vector, model, created_at, updated_at) "
            + "VALUES ($id, $bot, 'Fact', $text, $vector, $model, $now, $now)",
            ("$id", id), ("$bot", bot), ("$text", text), ("$vector", MemoryMarshal.AsBytes<float>(model.Embed(text)).ToArray()),
            ("$model", model.Name), ("$now", host.Clock.GetUtcNow()));
        return id;
    }

    private static List<string> Rows(RunningHost host, string sql) =>
        host.App.Services.GetRequiredService<Database>().Query(sql, row => row.GetString(0));
}
