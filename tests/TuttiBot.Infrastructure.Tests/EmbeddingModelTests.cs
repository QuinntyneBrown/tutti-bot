using System.Net.Sockets;
using Microsoft.Extensions.Logging.Abstractions;
using TuttiBot.Application.Memory;
using TuttiBot.Infrastructure.Embeddings;
using TuttiBot.Testing;

namespace TuttiBot.Infrastructure.Tests;

/// <summary>Runs the real model, which `npm run fetch:model` puts into models/.</summary>
public sealed class EmbeddingModelTests : IDisposable
{
    private static readonly string Fetched = Path.Combine(Repository.Root, "models", "all-MiniLM-L6-v2");
    private readonly TempFolder folder = new();

    public void Dispose() => folder.Dispose();

    // Traces to: L2-018
    [Fact]
    public void Close_sentences_score_higher_than_unrelated_ones_without_a_network()
    {
        using var watch = new SocketWatch();
        using var model = Load(Fetched);
        Assert.True(model.Available, model.Problem + " Run npm run fetch:model.");

        var allergy = model.Embed("Ana is allergic to peanuts");
        var close = Dot(allergy, model.Embed("Which nuts make Ana ill?"));
        var unrelated = Dot(allergy, model.Embed("The train to Lisbon leaves at nine"));

        Assert.True(close > unrelated + 0.2, $"{close} against {unrelated}");
        Assert.Equal(IEmbeddingModel.Dimensions, allergy.Length);
        Assert.Equal(1.0, Dot(allergy, allergy), 3);
        Assert.Equal(allergy, model.Embed("ana is ALLERGIC to peanuts"));
        Assert.Empty(watch.Heard);

        // More words than the model reads, and none.
        Assert.All(new[] { string.Join(' ', Enumerable.Repeat("synthetic", 2000)), "" }, text => Assert.Equal(IEmbeddingModel.Dimensions, model.Embed(text).Length));
    }

    // Traces to: L2-018
    [Fact]
    public async Task The_watch_hears_a_connection()
    {
        using var listener = new TcpListener(System.Net.IPAddress.Loopback, 0);
        listener.Start();
        using var watch = new SocketWatch();
        using var client = new TcpClient();

        await client.ConnectAsync((System.Net.IPEndPoint)listener.LocalEndpoint);

        Assert.NotEmpty(watch.Heard);
    }

    // Traces to: L2-018
    [Fact]
    public void A_missing_or_altered_file_is_not_loaded_and_says_so()
    {
        using var missing = Load(folder.Path);
        Assert.Equal((false, "The memory model's file model.onnx is missing. Install Tutti Bot again."), (missing.Available, missing.Problem));
        Assert.Throws<InvalidOperationException>(() => missing.Embed("text"));

        File.WriteAllText(Path.Combine(folder.Path, "model.onnx"), "not the model");
        using var altered = Load(folder.Path);
        Assert.Equal((false, "The memory model's file model.onnx is damaged. Install Tutti Bot again."), (altered.Available, altered.Problem));
    }

    private static OnnxEmbeddingModel Load(string folder)
    {
        var model = new OnnxEmbeddingModel(new EmbeddingFiles(folder), NullLogger<OnnxEmbeddingModel>.Instance);
        model.TryLoad();
        return model;
    }

    private static double Dot(float[] one, float[] other) => one.Zip(other, (a, b) => (double)a * b).Sum();
}
