using System.Text.Json;

namespace TuttiBot.Application.Actions;

public interface IActionKind
{
    string Kind { get; }

    /// <summary>The values the kind takes and what it does, as the thinking prompt says it.</summary>
    string Use { get; }

    string? Refuse(JsonElement values);
}
