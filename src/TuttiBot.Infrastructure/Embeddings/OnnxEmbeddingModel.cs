using System.Numerics.Tensors;
using Microsoft.Extensions.Logging;
using Microsoft.ML.OnnxRuntime;
using TuttiBot.Application.Memory;

namespace TuttiBot.Infrastructure.Embeddings;

/// <summary>Runs all-MiniLM-L6-v2 in this process, on the processor and without a network (ADR 0020).</summary>
public sealed partial class OnnxEmbeddingModel(EmbeddingFiles files, ILogger<OnnxEmbeddingModel> logger) : IEmbeddingModel, IDisposable
{
    private readonly Lock one = new();
    private volatile Loaded? loaded;

    public string Name => "all-MiniLM-L6-v2";

    public bool Available => loaded is not null;

    public string? Problem { get; private set; } = "The memory model is not loaded yet.";

    public bool TryLoad()
    {
        lock (one)
        {
            if (loaded is not null)
            {
                return true;
            }

            try
            {
                Problem = files.Problem();
                if (Problem is null)
                {
                    OrtEnv.Instance().DisableTelemetryEvents();
                    using var options = new SessionOptions { LogSeverityLevel = OrtLoggingLevel.ORT_LOGGING_LEVEL_ERROR };
                    loaded = new(new WordPieceTokenizer(files.Words), new InferenceSession(files.Model, options));
                }
            }
            catch (Exception failure) when (failure is OnnxRuntimeException or IOException or UnauthorizedAccessException
                or DllNotFoundException or TypeInitializationException)
            {
                Problem = "The memory model could not be loaded on this computer.";
                LogFailed(logger, failure);
            }

            if (Problem is not null)
            {
                LogUnavailable(logger, Problem);
            }

            return loaded is not null;
        }
    }

    public float[] Embed(string text)
    {
        var (tokenizer, session) = loaded ?? throw new InvalidOperationException(Problem);
        var tokens = tokenizer.Cut(text);
        long[] shape = [1, tokens.Length];
        using var ids = OrtValue.CreateTensorValueFromMemory(tokens, shape);
        using var mask = OrtValue.CreateTensorValueFromMemory(Enumerable.Repeat(1L, tokens.Length).ToArray(), shape);
        using var kinds = OrtValue.CreateTensorValueFromMemory(new long[tokens.Length], shape);
        using var run = new RunOptions();
        using var results = session.Run(
            run,
            new Dictionary<string, OrtValue> { ["input_ids"] = ids, ["attention_mask"] = mask, ["token_type_ids"] = kinds },
            session.OutputNames);
        return Pool(results[0].GetTensorDataAsSpan<float>());
    }

    public void Dispose() => loaded?.Session.Dispose();

    /// <summary>The mean of the vectors of all tokens, brought to length one.</summary>
    private static float[] Pool(ReadOnlySpan<float> tokens)
    {
        var sum = new float[IEmbeddingModel.Dimensions];
        for (var at = 0; at < tokens.Length; at += sum.Length)
        {
            TensorPrimitives.Add(sum, tokens.Slice(at, sum.Length), sum);
        }

        TensorPrimitives.Divide(sum, TensorPrimitives.Norm(sum), sum);
        return sum;
    }

    private sealed record Loaded(WordPieceTokenizer Tokenizer, InferenceSession Session);

    [LoggerMessage(1, LogLevel.Error, "The memory model did not load")]
    private static partial void LogFailed(ILogger logger, Exception failure);

    [LoggerMessage(2, LogLevel.Warning, "Memories are not indexed: {Problem}")]
    private static partial void LogUnavailable(ILogger logger, string problem);
}
