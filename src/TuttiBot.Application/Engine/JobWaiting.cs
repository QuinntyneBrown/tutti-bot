using System.Text.Json;

namespace TuttiBot.Application.Engine;

/// <summary>Why no computer has taken the job yet, as Tutti words it.</summary>
public sealed record JobWaiting(string Reason, string Message, DateTimeOffset? Until)
{
    public static JobWaiting Read(JsonElement waiting) => new(
        waiting.GetProperty("reason").GetString()!,
        waiting.GetProperty("message").GetString()!,
        waiting.TryGetProperty("until", out var until) ? until.GetDateTimeOffset() : null);
}
