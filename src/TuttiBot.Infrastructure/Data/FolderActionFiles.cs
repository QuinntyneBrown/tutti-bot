using System.Security.Cryptography;
using TuttiBot.Application.Actions;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Infrastructure.Data;

/// <summary>Keeps an action's files in <c>action-files/&lt;action ID&gt;</c> of the data folder.</summary>
public sealed class FolderActionFiles(DataFolder data) : IActionFiles
{
    public IReadOnlyList<ActionFile> Of(Guid actionId)
    {
        var folder = new DirectoryInfo(Path.Combine(data.Path, "action-files", actionId.ToString("D")));
        return folder.Exists
            ? [.. folder.EnumerateFiles().OrderBy(file => file.Name, StringComparer.Ordinal).Select(Read)]
            : [];
    }

    private static ActionFile Read(FileInfo file)
    {
        using var content = file.OpenRead();
        return new ActionFile(file.Name, content.Length, Convert.ToHexStringLower(SHA256.HashData(content)));
    }
}
