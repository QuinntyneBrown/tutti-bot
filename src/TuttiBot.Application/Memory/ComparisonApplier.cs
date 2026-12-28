using System.Text.Json;
using Microsoft.Extensions.Logging;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Chat;
using TuttiBot.Application.Engine;
using TuttiBot.Domain.Engine;
using TuttiBot.Domain.Memories;

namespace TuttiBot.Application.Memory;

/// <summary>Does what a comparison decided, as far as each item was offered that choice.</summary>
public sealed partial class ComparisonApplier(
    IMemoryStore memories,
    IEmbeddingModel model,
    HostVoice voice,
    ChangeFeed changes,
    TimeProvider clock,
    ILogger<ComparisonApplier> logger)
    : IJobResultHandler
{
    public RequestPurpose Purpose => RequestPurpose.Compare;

    public string? OutputSchema => ComparisonSchema.Json;

    public void Handle(EngineRequest request)
    {
        if (memories.Batch(request.BatchId!.Value) is not { State: ExtractionState.Comparing } batch)
        {
            return;
        }

        if (request.Withdrawn)
        {
            memories.CompareLater(batch, clock.GetUtcNow());
            return;
        }

        if (request.State != RequestState.Succeeded || !model.Available)
        {
            LogFailed(logger, request.Id, batch.Attempts);
            if (batch.Attempts == 1 && AnswerRetryPolicy.GaveUp(request))
            {
                voice.Say(request.BotId,
                    "I couldn’t save what I learned: the model’s reply didn’t match the expected form twice. I’ll try again later.");
            }

            memories.CompareLater(batch, clock.GetUtcNow() + batch.Pause);
            return;
        }

        using var output = JsonDocument.Parse(request.Result!);
        var decisions = output.RootElement.GetProperty("decisions").EnumerateArray()
            .DistinctBy(decision => decision.GetProperty("item").GetInt32())
            .ToDictionary(decision => decision.GetProperty("item").GetInt32());
        memories.Apply(batch, [.. memories.Items(batch.Id)
            .Where(item => item.Offered.Count > 0)
            .Select(item => (item, decisions.TryGetValue(item.Ordinal, out var decision) ? Change(batch, item, decision) : null))]);
        changes.Publish("memories", batch.BotId);
    }

    /// <summary>Null changes nothing. A memory's own ID replaces it; a new one adds.</summary>
    private Domain.Memories.Memory? Change(ExtractionBatch batch, ComparedItem item, JsonElement decision)
    {
        var id = Guid.NewGuid();
        switch (decision.GetProperty("decision").GetString())
        {
            case "add":
                break;
            case "replace" when decision.TryGetProperty("memoryId", out var named) && Guid.TryParse(named.GetString(), out id)
                && item.Offered.Contains(id):
                break;
            case "replace":
                LogRejected(logger, batch.Id, item.Ordinal);
                return null;
            default:
                return null;
        }

        var now = clock.GetUtcNow();
        return new(id, batch.BotId, item.Type, item.Text, item.Sources, now, now)
        {
            Vector = model.Embed(item.Text),
            Model = model.Name,
        };
    }

    [LoggerMessage(1, LogLevel.Warning, "Comparison {RequestId} gave no usable answer on try {Attempt}; it is asked again later")]
    private static partial void LogFailed(ILogger logger, Guid requestId, int attempt);

    [LoggerMessage(2, LogLevel.Warning, "Batch {BatchId} item {Item} named a memory it was not offered, so nothing changed")]
    private static partial void LogRejected(ILogger logger, Guid batchId, int item);
}
