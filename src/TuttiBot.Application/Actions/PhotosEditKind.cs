using System.Text.Json;
using TuttiBot.Application.Changes;

namespace TuttiBot.Application.Actions;

public sealed class PhotosEditKind(IWatchedFolders folders) : IActionKind
{
    public const string Name = "photos.edit";
    public const int MostFiles = 20;
    public const int InstructionLength = 2_000;
    private const int PathLength = 1_000;

    public string Kind => Name;

    public string Use =>
        """{"files":["full path"],"instruction":"…"} edits copies of photos from your watched folders and checks that the originals are unchanged.""";

    public string? Refuse(JsonElement values) => FieldRule.Refuse(
        values,
        new FieldRule("files", ArePaths),
        FieldRule.Text("instruction", InstructionLength));

    public string? Refuse(JsonElement values, Guid botId)
    {
        if (Refuse(values) is { } why)
        {
            return why;
        }

        var paths = Paths(values);
        return paths.Any(path => folders.Resolve(botId, path) is null)
            ? "A photo is not in a watched folder"
            : paths.DistinctBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase).Count() < paths.Count
                ? "Two photos have the same name"
                : null;
    }

    public static IReadOnlyList<string> Paths(JsonElement values) =>
        [.. values.GetProperty("files").EnumerateArray().Select(path => path.GetString()!)];

    private static bool ArePaths(JsonElement value) =>
        value.ValueKind == JsonValueKind.Array
        && value.GetArrayLength() is > 0 and <= MostFiles
        && value.EnumerateArray().All(path => FieldRule.IsText(path, PathLength));
}
