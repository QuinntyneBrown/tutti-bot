using System.Globalization;
using System.Text.Json;

namespace TuttiBot.Application.Actions;

/// <summary>One field a kind's values may hold. Any other field is refused (L2-033).</summary>
public sealed record FieldRule(string Name, Func<JsonElement, bool> Accepts, bool Required = true)
{
    public static FieldRule Text(string name, int max, bool required = true) => new(name, value => IsText(value, max), required);

    /// <summary>Why the values do not fit the rules, or null when they do.</summary>
    public static string? Refuse(JsonElement values, params FieldRule[] rules)
    {
        try
        {
            if (values.ValueKind != JsonValueKind.Object)
            {
                return "The values must be an object";
            }

            var given = values.EnumerateObject().Select(field => field.Name).ToList();
            if (given.Find(name => !rules.Any(rule => rule.Name == name)) is { } unknown)
            {
                return $"Unknown value: {unknown}";
            }

            return given.Count != given.Distinct().Count()
                ? "A value is given twice"
                : rules.FirstOrDefault(rule => values.TryGetProperty(rule.Name, out var value) ? !rule.Accepts(value) : rule.Required) is { } broken
                    ? $"Missing or invalid value: {broken.Name}"
                    : null;
        }
        catch (InvalidOperationException)
        {
            return "A value holds broken text"; // Lone surrogates.
        }
    }

    public static bool IsText(JsonElement value, int max) => value.ValueKind == JsonValueKind.String
        && value.GetString() is { } text && !string.IsNullOrWhiteSpace(text) && text.Length <= max;

    public static bool IsDay(JsonElement value) => value.ValueKind == JsonValueKind.String
        && DateOnly.TryParseExact(value.GetString(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

    public static bool IsId(JsonElement value) => value.ValueKind == JsonValueKind.String && value.TryGetGuid(out _);
}
