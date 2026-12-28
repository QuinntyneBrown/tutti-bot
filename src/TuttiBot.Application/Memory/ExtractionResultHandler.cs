using System.Text.Json;
using Microsoft.Extensions.Logging;
using TuttiBot.Application.Chat;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Think;
using TuttiBot.Domain.Engine;
using TuttiBot.Domain.Memories;

namespace TuttiBot.Application.Memory;

/// <summary>Saves what an extraction found to be compared, or has the same messages read again later.</summary>
public sealed partial class ExtractionResultHandler(
    IMemoryStore memories,
    ComparisonService comparison,
    SecretGuard guard,
    HostVoice voice,
    TimeProvider clock,
    ILogger<ExtractionResultHandler> logger)
    : IJobResultHandler
{
    public RequestPurpose Purpose => RequestPurpose.Extract;

    public string? OutputSchema => ExtractionSchema.Json;

    public void Handle(EngineRequest request)
    {
        if (memories.Batch(request.BatchId!.Value) is not { State: ExtractionState.Open } batch)
        {
            return;
        }

        if (request.Withdrawn)
        {
            memories.Fail(batch, clock.GetUtcNow());
            return;
        }

        if (request.State != RequestState.Succeeded)
        {
            LogFailed(logger, request.Id, batch.Attempts);
            if (batch.Attempts == 1 && AnswerRetryPolicy.GaveUp(request))
            {
                voice.Say(request.BotId,
                    "I couldn’t learn from our last messages: the model’s reply didn’t match the expected form twice. I’ll read them again later.");
            }

            memories.Fail(batch, clock.GetUtcNow() + batch.Pause);
            return;
        }

        using var output = JsonDocument.Parse(request.Result!);
        memories.Read(batch, [.. Items(batch, output.RootElement.GetProperty("items"))]);
        comparison.StartDue();
    }

    /// <summary>Drops an item that cites a message the job was not given, holds a secret or repeats a record.</summary>
    private IEnumerable<ComparedItem> Items(ExtractionBatch batch, JsonElement items)
    {
        var (citable, records, ordinal) = (memories.Citable(batch), memories.RecordValues(batch.BotId), 0);
        foreach (var item in items.EnumerateArray())
        {
            var text = item.GetProperty("text").GetString()!.Trim();
            var sources = item.GetProperty("sourceMessageIds").EnumerateArray()
                .Select(id => Guid.TryParse(id.GetString(), out var message) ? message : Guid.Empty).Distinct().ToList();
            if (text.Length > 0 && sources.All(citable.Contains) && !records.Contains(text) && !guard.Holds(text))
            {
                yield return new(
                    ++ordinal, Enum.Parse<MemoryType>(item.GetProperty("type").GetString()!, ignoreCase: true), text, sources, []);
            }
        }
    }

    [LoggerMessage(1, LogLevel.Warning, "Extraction {RequestId} gave no usable answer on try {Attempt}; its messages are read again later")]
    private static partial void LogFailed(ILogger logger, Guid requestId, int attempt);
}
