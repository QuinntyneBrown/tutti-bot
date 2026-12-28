using System.Text.Json;

namespace TuttiBot.Application.Actions;

public sealed class MessageOwnerKind : IActionKind
{
    private const string Invalid = "The values must be only a non-empty text";
    public string Kind => "message.owner";
    public string Use => """{"text":"…"} replies to the owner.""";
    public string? Refuse(JsonElement values)
    {
        try
        {
            return values.EnumerateObject().Count() == 1 && values.TryGetProperty("text", out var text)
                && text.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(text.GetString()) ? null : Invalid;
        }
        catch (InvalidOperationException) { return Invalid; }
    }
}
