using System.Security.Cryptography;
using TuttiBot.Application.Actions;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Infrastructure.Data;

/// <summary>Keeps an action's files in <c>action-files/&lt;action ID&gt;</c> of the data folder.</summary>
public sealed class FolderActionFiles(DataFolder data) : IActionFiles
{
    /// <summary>All files of one action together; mail servers take little more.</summary>
    private const long MostBytes = 16 * 1024 * 1024;

    public IReadOnlyList<ActionFile> Of(Guid actionId)
    {
        var folder = Folder(actionId);
        return folder.Exists
            ? [.. folder.EnumerateFiles().OrderBy(file => file.Name, StringComparer.Ordinal).Select(Read)]
            : [];
    }

    public bool TryKeep(Guid actionId, IReadOnlyList<string> paths)
    {
        if (paths.Sum(path => new FileInfo(path).Length) > MostBytes)
        {
            return false;
        }

        var folder = Folder(actionId);
        if (folder.Exists)
        {
            folder.Delete(recursive: true);
        }

        foreach (var path in paths)
        {
            folder.Create();
            File.Copy(path, Path.Combine(folder.FullName, Path.GetFileName(path)));
        }

        return true;
    }

    public byte[] Read(Guid actionId, ActionFile file)
    {
        var content = File.ReadAllBytes(Path.Combine(Folder(actionId).FullName, file.Name));
        return Convert.ToHexStringLower(SHA256.HashData(content)) == file.Sha256
            ? content
            : throw new IOException($"{file.Name} has changed since it was shown.");
    }

    public void Copy(Guid from, Guid to)
    {
        if (Folder(from) is { Exists: true } folder)
        {
            var target = Directory.CreateDirectory(Folder(to).FullName);
            foreach (var file in folder.EnumerateFiles())
            {
                file.CopyTo(Path.Combine(target.FullName, file.Name), overwrite: true);
            }
        }
    }

    private DirectoryInfo Folder(Guid actionId) => new(Path.Combine(data.Path, "action-files", actionId.ToString("D")));

    private static ActionFile Read(FileInfo file)
    {
        using var content = file.OpenRead();
        return new ActionFile(file.Name, content.Length, Convert.ToHexStringLower(SHA256.HashData(content)));
    }
}
