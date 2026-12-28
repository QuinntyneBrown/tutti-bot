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
        routes.MapPost("/api/bots/{botId:guid}/watchlist/{itemId:guid}/confirm", (Guid botId, Guid itemId, WatchService watch) =>
            watch.Confirm(botId, itemId) ? Results.NoContent() : Results.NotFound());
    }
}
