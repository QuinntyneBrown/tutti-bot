using System.Numerics.Tensors;
using System.Runtime.InteropServices;
using TuttiBot.Application.Bots;
using TuttiBot.Application.Memory;

namespace TuttiBot.Infrastructure.Data;

/// <summary>Compares with every memory of the bot, read from the database each time (ADR 0019).</summary>
public sealed class SqliteMemoryVectorIndex(Database database) : IMemoryVectorIndex
{
    public IReadOnlyList<MemoryMatch> Nearest(BotScope scope, float[] vector, string model, int count, double floor)
    {
        var best = new PriorityQueue<Guid, double>();
        foreach (var (id, score) in database.Query(
            "SELECT id, vector FROM memories WHERE bot_id = $bot AND model = $model AND vector IS NOT NULL",
            r => (r.Id(0), Score: (double)TensorPrimitives.Dot(vector, MemoryMarshal.Cast<byte, float>(r.GetFieldValue<byte[]>(1)))),
            ("$bot", scope.BotId), ("$model", model)))
        {
            if (score >= floor)
            {
                best.Enqueue(id, score);
                if (best.Count > count)
                {
                    best.Dequeue();
                }
            }
        }

        var found = new List<MemoryMatch>();
        while (best.TryDequeue(out var id, out var score))
        {
            found.AddRange(database.Query(
                "SELECT text, untrusted FROM memories WHERE id = $id AND bot_id = $bot",
                r => new MemoryMatch(id, r.GetString(0), score, r.GetBoolean(1)),
                ("$id", id), ("$bot", scope.BotId)));
        }

        found.Reverse();
        return found;
    }
}
