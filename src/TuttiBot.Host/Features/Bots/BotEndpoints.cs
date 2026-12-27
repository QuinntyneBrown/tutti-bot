using TuttiBot.Application.Bots;
using TuttiBot.Application.Changes;
using TuttiBot.Domain.Bots;

namespace TuttiBot.Host.Features.Bots;

public sealed class BotEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/bots", (IBotStore bots) => bots.List().Select(BotView.Of));
        routes.MapGet("/api/bots/{id:guid}", (Guid id, IBotStore bots) =>
            bots.Find(id) is { } bot ? Results.Ok(BotView.Of(bot)) : Results.NotFound());
        routes.MapPost("/api/bots", (NewBot request, IBotStore bots, ChangeFeed changes) =>
        {
            var bot = Bot.Create(request.Name!, request.Purpose!);
            bots.Add(bot);
            changes.Publish("bots", bot.Id);
            return Results.Created($"/api/bots/{bot.Id}", BotView.Of(bot));
        });
    }
}
