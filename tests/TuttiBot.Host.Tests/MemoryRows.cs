using System.Runtime.InteropServices;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Memory;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

/// <summary>Puts synthetic memories in the database, as an extraction would.</summary>
internal static class MemoryRows
{
    public static Guid Remember(this RunningHost host, Guid bot, string text, params Guid[] sources)
    {
        var id = Guid.NewGuid();
        var model = host.App.Services.GetRequiredService<IEmbeddingModel>();
        var database = host.App.Services.GetRequiredService<Database>();
        database.Execute(
            "INSERT INTO memories (id, bot_id, type, text, vector, model, created_at, updated_at) "
            + "VALUES ($id, $bot, 'Fact', $text, $vector, $model, $now, $now)",
            ("$id", id), ("$bot", bot), ("$text", text), ("$vector", MemoryMarshal.AsBytes<float>(model.Embed(text)).ToArray()),
            ("$model", model.Name), ("$now", host.Clock.GetUtcNow()));
        foreach (var source in sources)
        {
            database.Execute(
                "INSERT INTO memory_sources (memory_id, bot_id, message_id) VALUES ($id, $bot, $source)",
                ("$id", id), ("$bot", bot), ("$source", source));
        }

        return id;
    }
}
