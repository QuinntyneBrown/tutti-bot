using TuttiBot.Application.Bots;
using TuttiBot.Application.Memory;

namespace TuttiBot.Host.Features.Memories;

public sealed class MemoryEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes) => routes.MapDelete("/api/bots/{botId:guid}/memories/{memoryId:guid}",
        (Guid botId, Guid memoryId, IBotStore bots, MemoryService memories) =>
            bots.Find(botId) is { } bot && memories.Delete(new BotScope(bot.Id), memoryId) ? Results.NoContent() : Results.NotFound());
}
