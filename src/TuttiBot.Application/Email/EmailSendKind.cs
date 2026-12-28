using System.Text.Json;
using System.Text.Json.Nodes;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Changes;
using TuttiBot.Domain.Email;

namespace TuttiBot.Application.Email;

public sealed class EmailSendKind(IWatchedFolders folders) : IActionKind
{
    public const string Name = "email.send";
    public const int SubjectLength = 200;
    public const int BodyLength = 20_000;
    public const int MostAttachments = 10;
    private const int PathLength = 1000;

    public string Kind => Name;

    public string Use =>
        """{"to":"…","subject":"…","body":"…","attachments":["full path"]} sends one plain email to one address. Attach only files from your watched folders, or leave attachments out.""";

    public string? Refuse(JsonElement values) => FieldRule.Refuse(
        values,
        new FieldRule("to", value => value.ValueKind == JsonValueKind.String && EmailAddress.IsOne(value.GetString())),
        new FieldRule("subject", value => FieldRule.IsText(value, SubjectLength) && !value.GetString()!.Any(char.IsControl)),
        FieldRule.Text("body", BodyLength),
        new FieldRule("attachments", ArePaths, Required: false));

    public string? Refuse(JsonElement values, Guid botId)
    {
        if (Refuse(values) is { } why)
        {
            return why;
        }

        var files = new EmailSend(values).Attachments;
        return files.Any(path => folders.Resolve(botId, path) is null) ? "An attachment is not in a watched folder"
            : files.DistinctBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase).Count() < files.Count ? "Two attachments have the same name"
            : null;
    }

    /// <summary>
    /// Research text reads "(at)" where an address had its sign, so a bot may repeat that. Only the recipient is turned
    /// back, before the owner is shown it (ADR 0021).
    /// </summary>
    public JsonElement Settle(JsonElement values)
    {
        if (values.ValueKind != JsonValueKind.Object || !values.TryGetProperty("to", out var to) || to.ValueKind != JsonValueKind.String
            || !to.GetString()!.Contains("(at)", StringComparison.Ordinal))
        {
            return values;
        }

        var settled = JsonObject.Create(values)!;
        settled["to"] = to.GetString()!.Replace("(at)", "@", StringComparison.Ordinal);
        return JsonSerializer.SerializeToElement(settled);
    }

    public IReadOnlyList<string> Files(JsonElement values, Guid botId) =>
        [.. new EmailSend(values).Attachments.Select(path => folders.Resolve(botId, path)).OfType<string>()];

    private static bool ArePaths(JsonElement value) => value.ValueKind == JsonValueKind.Array
        && value.GetArrayLength() <= MostAttachments && value.EnumerateArray().All(path => FieldRule.IsText(path, PathLength));
}
