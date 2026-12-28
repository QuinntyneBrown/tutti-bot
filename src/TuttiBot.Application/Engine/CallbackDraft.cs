using System.Text.Json;
using System.Text.Json.Nodes;

namespace TuttiBot.Application.Engine;

/// <summary>
/// Puts the callback in the draft of a local job. The saved draft has a placeholder where the sent one has the
/// secret, so a retry sends the same bytes and the database holds no secret.
/// </summary>
public static class CallbackDraft
{
    /// <summary>More than a callback adds to a draft.</summary>
    public const int Room = 512;

    // Its bare quotes cannot stand in a JSON string, so no prompt can hold it.
    private const string Placeholder = "\"secret\":\"-\"";

    public static string Add(string body, string? address)
    {
        var draft = JsonNode.Parse(body)!.AsObject();
        if (address is null || draft["localOnly"]?.GetValue<bool>() != true)
        {
            return body;
        }

        draft["callback"] = new JsonObject { ["url"] = address, ["secret"] = "-" };
        return draft.ToJsonString(JobFactory.Json);
    }

    public static string WithSecret(string body, Func<string> secret)
    {
        var at = body.LastIndexOf(Placeholder, StringComparison.Ordinal);
        return at < 0 ? body : body[..at] + $"\"secret\":{JsonSerializer.Serialize(secret())}" + body[(at + Placeholder.Length)..];
    }
}
