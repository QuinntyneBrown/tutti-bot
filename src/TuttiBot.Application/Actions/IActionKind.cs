using System.Text.Json;

namespace TuttiBot.Application.Actions;

public interface IActionKind
{
    string Kind { get; }

    /// <summary>The values the kind takes and what it does, as the thinking prompt says it.</summary>
    string Use { get; }

    /// <summary>Why the values do not fit the kind, or null when they do.</summary>
    string? Refuse(JsonElement values);

    /// <summary>Also why they do not fit this bot, for a kind whose values name something the bot must own.</summary>
    string? Refuse(JsonElement values, Guid botId) => Refuse(values);

    /// <summary>The values as they are kept, checked and shown to the owner.</summary>
    JsonElement Settle(JsonElement values) => values;

    /// <summary>The files that values which are not refused name. The gate keeps a copy of each with the action.</summary>
    IReadOnlyList<string> Files(JsonElement values, Guid botId) => [];
}
