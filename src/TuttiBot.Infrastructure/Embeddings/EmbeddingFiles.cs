using System.Security.Cryptography;

namespace TuttiBot.Infrastructure.Embeddings;

/// <summary>The folder with the model's two files. Only the exact files of ADR 0020 are ever loaded.</summary>
public sealed record EmbeddingFiles(string Folder)
{
    private const string ModelDigest = "6fd5d72fe4589f189f8ebc006442dbb529bb7ce38f8082112682524616046452";
    private const string WordsDigest = "07eced375cec144d27c900241f3e339478dec958f92fddbc551f295c992038a3";

    public string Model => Path.Combine(Folder, "model.onnx");

    public string Words => Path.Combine(Folder, "vocab.txt");

    /// <summary>In plain words what is wrong with the files, or null.</summary>
    public string? Problem() => Problem(Model, ModelDigest) ?? Problem(Words, WordsDigest);

    private static string? Problem(string path, string digest)
    {
        if (!File.Exists(path))
        {
            return $"The memory model's file {Path.GetFileName(path)} is missing. Install Tutti Bot again.";
        }

        using var file = File.OpenRead(path);
        return Convert.ToHexStringLower(SHA256.HashData(file)) == digest
            ? null
            : $"The memory model's file {Path.GetFileName(path)} is damaged. Install Tutti Bot again.";
    }
}
