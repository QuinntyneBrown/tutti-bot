using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Memory;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class DeferredIndexingTests : HostTest
{
    // Traces to: L2-015, L2-018, L2-019, L2-064, L2-072
    [Fact]
    [FailureRow("Embedding model unavailable")]
    public async Task Messages_and_corrected_memories_are_kept_reported_and_indexed_once_when_model_returns()
    {
        var model = new FakeEmbeddingModel { Available = false };
        await using var host = await TestHosting.StartAsync(
            new() { DataFolder = Folder.Path, Port = 0, PollInterval = TimeSpan.FromMilliseconds(50) },
            Tutti.Url,
            Tutti.Token,
            replace: services => services.AddSingleton<IEmbeddingModel>(model));
        await host.SignInAsync();
        var bot = await host.CreateBotAsync("Scout");

        // Chat keeps working while the embedding model is unavailable.
        await host.SendAsync(bot, "Remember I prefer dark mode");
        await host.TranscriptAsync(bot, messages => messages.Count == 2);

        // Seed an unindexed memory row (vector IS NULL).
        var db = host.App.Services.GetRequiredService<Database>();
        var memoryId = Guid.NewGuid();
        var now = host.Clock.GetUtcNow();
        db.Execute(
            "INSERT INTO memories (id, bot_id, type, text, vector, model, owner_corrected, created_at, updated_at) "
            + "VALUES ($id, $bot, 'Preference', 'Prefers dark mode', NULL, NULL, 1, $at, $at)",
            ("$id", memoryId), ("$bot", bot), ("$at", now));

        var status = await host.Client.GetFromJsonAsync<JsonElement>("/api/status");
        Assert.Contains(status.EnumerateArray(), item =>
            item.GetProperty("kind").GetString() == "embedding"
            && item.GetProperty("text").GetString()!.Contains("waiting", StringComparison.OrdinalIgnoreCase));

        // Model becomes available -> deferred indexer catches up once.
        model.Available = true;
        var indexer = host.App.Services.GetRequiredService<DeferredIndexer>();
        Assert.Equal(1, indexer.IndexPending());
        Assert.Equal(0, indexer.IndexPending());

        var storedModel = db.Query(
            "SELECT model FROM memories WHERE id = $id", r => r.IsDBNull(0) ? null : r.GetString(0), ("$id", memoryId)).Single();
        Assert.Equal(model.Name, storedModel);
        var hasVector = db.Query(
            "SELECT vector IS NOT NULL FROM memories WHERE id = $id", r => r.GetBoolean(0), ("$id", memoryId)).Single();
        Assert.True(hasVector);

        var cleared = await host.Client.GetFromJsonAsync<JsonElement>("/api/status");
        Assert.DoesNotContain(cleared.EnumerateArray(), item => item.GetProperty("kind").GetString() == "embedding");
    }
}
