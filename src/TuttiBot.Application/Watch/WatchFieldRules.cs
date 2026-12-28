using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Domain.Watch;

namespace TuttiBot.Application.Watch;

/// <summary>The fields of an item that a bot may write. A field it does not name stays as it is.</summary>
public static class WatchFieldRules
{
    public const string Fields =
        "\"url\":\"https://…\"|null,\"interval\":\"hourly|daily|weekly\",\"targetPrice\":{\"amount\":…,\"currency\":\"GBP\"}|null";

    public static FieldRule[] All(bool adds) =>
    [
        FieldRule.Text("description", WatchItem.DescriptionLength, required: adds),
        new("url", value => IsNull(value) || (value.ValueKind == JsonValueKind.String && WatchItem.IsWebAddress(value.GetString()!)), false),
        new("interval", value => value.ValueKind == JsonValueKind.String && Interval(value) is not null, adds),
        new("targetPrice", value => IsNull(value) || Price(value) is { Valid: true, Amount: > 0 }, false),
    ];

    /// <summary>The item with the fields that <paramref name="values"/> names, which must fit the rules.</summary>
    public static WatchItem Apply(WatchItem item, JsonElement values, DateTimeOffset now) => item.Edit(
        values.TryGetProperty("description", out var description) ? description.GetString() : item.Description,
        values.TryGetProperty("url", out var url) ? url.GetString() : item.Url,
        values.TryGetProperty("interval", out var interval) ? Interval(interval)!.Value : item.Interval,
        values.TryGetProperty("targetPrice", out var target) ? Price(target) : item.Target,
        now);

    /// <summary>Null unless the value is an object with exactly an amount and a currency.</summary>
    public static Price? Price(JsonElement value) => value.ValueKind == JsonValueKind.Object
        && value.EnumerateObject().Count() == 2
        && value.TryGetProperty("amount", out var amount) && amount.ValueKind == JsonValueKind.Number && amount.TryGetDecimal(out var number)
        && value.TryGetProperty("currency", out var currency) && currency.ValueKind == JsonValueKind.String
            ? new(number, currency.GetString()!)
            : null;

    private static WatchInterval? Interval(JsonElement value) => value.GetString() switch
    {
        "hourly" => WatchInterval.Hourly,
        "daily" => WatchInterval.Daily,
        "weekly" => WatchInterval.Weekly,
        _ => null,
    };

    private static bool IsNull(JsonElement value) => value.ValueKind == JsonValueKind.Null;
}
