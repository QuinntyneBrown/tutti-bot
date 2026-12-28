using TuttiBot.Application.Bots;

namespace TuttiBot.Host.Features.Bots;

public sealed class BotEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/bots", (IBotStore bots) => bots.List().Select(BotView.Of));
        routes.MapGet("/api/bots/{id:guid}", (Guid id, IBotStore bots) =>
            bots.Find(id) is { } bot ? Results.Ok(BotView.Of(bot)) : Results.NotFound());
        routes.MapPost("/api/bots", (NewBot request, BotService bots) =>
        {
            var bot = bots.Create(request.Name, request.Purpose);
            return Results.Created($"/api/bots/{bot.Id}", BotView.Of(bot));
        });
        routes.MapPut("/api/bots/{id:guid}", (Guid id, BotEdit edit, BotService bots) =>
            bots.Edit(id, edit.Name, edit.Purpose, edit.AgentsFile) is { } bot
                ? Results.Ok(BotView.Of(bot))
                : Results.NotFound());
    }
}
