using System.Security.Cryptography;

namespace TuttiBot.Application.Actions;

/// <summary>Copies photo inputs into an isolated staging directory and verifies originals' SHA-256 hashes afterward (L2-039 AC4).</summary>
public static class PhotoStagingService
{
    public static PhotoStageResult Stage(IReadOnlyList<string> originals, string stagingDirectory)
    {
        Directory.CreateDirectory(stagingDirectory);
        var hashes = new Dictionary<string, string>(StringComparer.Ordinal);
        var staged = new List<string>(originals.Count);

        foreach (var path in originals)
        {
            var full = Path.GetFullPath(path);
            hashes[full] = HashFile(full);
            var copy = Path.Combine(stagingDirectory, Path.GetFileName(full));
            File.Copy(full, copy, overwrite: true);
            staged.Add(copy);
        }

        return new PhotoStageResult(stagingDirectory, hashes, staged);
    }

    public static PhotoCheckResult Verify(PhotoStageResult stage)
    {
        var changed = new List<string>();
        foreach (var (path, expectedHash) in stage.OriginalHashes)
        {
            if (!File.Exists(path) || HashFile(path) != expectedHash)
            {
                changed.Add(path);
            }
        }

        var stagedNames = stage.StagedFiles.Select(Path.GetFileName).ToHashSet(StringComparer.Ordinal);
        var added = Directory.Exists(stage.StagingDirectory)
            ? Directory.EnumerateFiles(stage.StagingDirectory)
                .Where(file => !stagedNames.Contains(Path.GetFileName(file)))
                .OrderBy(file => file, StringComparer.Ordinal)
                .ToList()
            : [];

        return new PhotoCheckResult(changed, added);
    }

    private static string HashFile(string path) =>
        Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
}
