using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;

namespace TuttiBot.Domain.Actions;

/// <summary>SHA-256 over one canonical JSON of an action's content: names in order, no spaces, files by name.</summary>
public static class ContentDigest
{
    public static string Of(ActionContent content)
    {
        var canonical = new JsonObject
        {
            ["botId"] = content.BotId.ToString("D"),
            ["files"] = new JsonArray([.. content.Files
                .OrderBy(file => file.Name, StringComparer.Ordinal)
                .Select(file => new JsonObject { ["name"] = file.Name, ["sha256"] = file.Sha256 })]),
            ["kind"] = content.Kind,
            ["values"] = Ordered(JsonNode.Parse(content.Values)),
        };
        if (content.Current is not null)
        {
            canonical["current"] = Ordered(JsonNode.Parse(content.Current));
        }

        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(canonical.ToJsonString())));
    }

    private static JsonNode? Ordered(JsonNode? node) => node switch
    {
        JsonObject fields => new JsonObject(fields
            .OrderBy(field => field.Key, StringComparer.Ordinal)
            .Select(field => KeyValuePair.Create(field.Key, Ordered(field.Value)))),
        JsonArray items => new JsonArray([.. items.Select(Ordered)]),
        _ => node?.DeepClone(),
    };
}
