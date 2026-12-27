using System.Text.Json;
using System.Text.Json.Nodes;
using Json.Schema;

namespace TuttiBot.Application.Think;

public sealed class AnswerValidator
{
    private static readonly JsonSchema Schema = JsonSchema.FromText(ThinkSchema.Json);

    /// <summary>The answer in <paramref name="output"/>, or null when it does not fit the schema.</summary>
    public AgentAnswer? Parse(string? output)
    {
        if (string.IsNullOrWhiteSpace(output))
        {
            return null;
        }

        try
        {
            var node = JsonNode.Parse(output);
            if (!Schema.Evaluate(node).IsValid)
            {
                return null;
            }

            using var document = JsonDocument.Parse(output);
            var actions = document.RootElement.GetProperty("actions").EnumerateArray()
                .Select(action => new ActionProposal(
                    action.GetProperty("kind").GetString()!,
                    action.GetProperty("values").Clone(),
                    action.GetProperty("reason").GetString()!))
                .ToList();
            return new AgentAnswer(actions, document.RootElement.GetProperty("more").GetBoolean());
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException) // lone surrogates
        {
            return null;
        }
    }
}
