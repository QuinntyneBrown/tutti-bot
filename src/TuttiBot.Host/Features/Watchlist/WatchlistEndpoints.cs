using TuttiBot.Application.Watch;

namespace TuttiBot.Host.Features.Watchlist;

public sealed class WatchlistEndpoints : IEndpointModule
{
    private const int PricesPerItem = 50;

    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/bots/{botId:guid}/watchlist", (Guid botId, IWatchStore items) =>
        {
            var readings = items.Readings(botId, PricesPerItem);
            return items.List(botId).Select(item => WatchItemView.Of(item, readings));
        });
        routes.MapPost("/api/bots/{botId:guid}/watchlist", (Guid botId, NewWatchItem typed, WatchService watch) =>
            watch.Add(botId, typed.Description, typed.Url, typed.Interval, typed.TargetPrice, typed.Currency) is { } item
                ? Results.Created($"/api/bots/{botId}/watchlist/{item.Id}", WatchItemView.Of(item, []))
                : Results.NotFound());
        routes.MapDelete("/api/bots/{botId:guid}/watchlist/{itemId:guid}", (Guid botId, Guid itemId, WatchService watch) =>
            watch.Stop(botId, itemId) ? Results.NoContent() : Results.NotFound());
        routes.MapPost("/api/bots/{botId:guid}/watchlist/{itemId:guid}/confirm", (Guid botId, Guid itemId, WatchService watch) =>
            watch.Confirm(botId, itemId) ? Results.NoContent() : Results.NotFound());
    }
}
