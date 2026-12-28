using TuttiBot.Application.Bots;
using TuttiBot.Application.Memory;

namespace TuttiBot.Host.Features.Memories;

public sealed class MemoryEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/bots/{botId:guid}/memories", (Guid botId, int? page, IBotStore bots, IMemoryReader memories) =>
            bots.Find(botId) is { } bot ? Results.Ok(memories.Page(new BotScope(bot.Id), page ?? 1)) : Results.NotFound());
        routes.MapGet("/api/bots/{botId:guid}/memories/{memoryId:guid}", (Guid botId, Guid memoryId, IBotStore bots, IMemoryReader memories) =>
            bots.Find(botId) is { } bot && memories.Find(new BotScope(bot.Id), memoryId) is { } memory ? Results.Ok(memory) : Results.NotFound());
        routes.MapPut("/api/bots/{botId:guid}/memories/{memoryId:guid}", (Guid botId, Guid memoryId, MemoryText correction, IBotStore bots, MemoryService memories) =>
            bots.Find(botId) is { } bot && memories.Correct(new BotScope(bot.Id), memoryId, correction.Text) is { } memory ? Results.Ok(memory) : Results.NotFound());
        routes.MapDelete("/api/bots/{botId:guid}/memories/{memoryId:guid}", (Guid botId, Guid memoryId, IBotStore bots, MemoryService memories) =>
            bots.Find(botId) is { } bot && memories.Delete(new BotScope(bot.Id), memoryId) ? Results.NoContent() : Results.NotFound());
    }
}
