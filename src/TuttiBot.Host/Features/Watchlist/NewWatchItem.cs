namespace TuttiBot.Host.Features.Watchlist;

/// <summary>What the owner typed, so that each refusal names its field.</summary>
public sealed record NewWatchItem(string? Description, string? Url, string? Interval, string? TargetPrice, string? Currency);
