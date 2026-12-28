using System.Text;
using TuttiBot.Application.Think;
using TuttiBot.Domain.Memories;

namespace TuttiBot.Application.Memory;

/// <summary>Shows each new item beside the memories it is near to.</summary>
public static class ComparisonPrompt
{
    public static string Write(IEnumerable<(ComparedItem Item, IReadOnlyList<MemoryMatch> Near)> items)
    {
        var data = new DataBlock();
        var text = new StringBuilder($"""
            A bot learned the new items below about its owner. Compare each with the memories listed under it and decide:
            "add" if it says something they do not, "replace" with the memoryId of the one memory that it corrects or brings up
            to date, or "ignore" if they already say it. Answer only with JSON that fits the schema, one decision for each item.
            {data.Rule}
            If you have no tool that writes files, reply with only the JSON value; it is saved for you.

            """);
        foreach (var (item, near) in items)
        {
            text.Append($"\n## Item {item.Ordinal}\n{data.Write("new item", item.Text)}\n");
            foreach (var memory in near)
            {
                text.Append(data.Write($"memory {memory.Id}", memory.Text)).Append('\n');
            }
        }

        return text.ToString();
    }
}
