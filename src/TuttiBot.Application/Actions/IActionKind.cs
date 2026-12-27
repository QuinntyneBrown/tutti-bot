using System.Text.Json;

namespace TuttiBot.Application.Actions;

public interface IActionKind
{
    string Kind { get; }
    bool RunsByDefault { get; }
    string? Refuse(JsonElement values);
}
