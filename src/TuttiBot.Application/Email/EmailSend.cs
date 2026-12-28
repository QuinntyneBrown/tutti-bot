using System.Text.Json;

namespace TuttiBot.Application.Email;

/// <summary>The values of an <c>email.send</c> that <see cref="EmailSendKind"/> let through.</summary>
public sealed class EmailSend(JsonElement values)
{
    public string To => values.GetProperty("to").GetString()!;

    public string Subject => values.GetProperty("subject").GetString()!;

    public string Body => values.GetProperty("body").GetString()!;

    /// <summary>The full paths of the files as proposed.</summary>
    public IReadOnlyList<string> Attachments => values.TryGetProperty("attachments", out var paths)
        ? [.. paths.EnumerateArray().Select(path => path.GetString()!)]
        : [];
}
