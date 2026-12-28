using TuttiBot.Application.Bots;
using TuttiBot.Application.Wake;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Wake;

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
        routes.MapPost("/api/bots/{id:guid}/pause", (Guid id, BotService bots) =>
            bots.SetStatus(id, BotStatus.Paused) is { } bot
                ? Results.Ok(BotView.Of(bot))
                : Results.NotFound());
        routes.MapPost("/api/bots/{id:guid}/resume", (Guid id, BotService bots, IWakeStore wakes, WakeQueue queue) =>
        {
            if (bots.SetStatus(id, BotStatus.Active) is not { } bot)
            {
                return Results.NotFound();
            }

            // Coalesce missed held wake-ups so each origin runs at most once on resume (L2-001 AC3).
            var held = wakes.Held(HeldReason.Paused)
                .Where(w => w.BotId == id)
                .OrderByDescending(w => w.CreatedAt)
                .ToList();
            var seen = new HashSet<WakeOrigin>();
            foreach (var wake in held)
            {
                if (seen.Add(wake.Origin))
                {
                    wakes.SetState(wake.Id, WakeState.Pending);
                    queue.Enqueue(wake with { State = WakeState.Pending, HeldReason = null });
                }
                else
                {
                    wakes.SetState(wake.Id, WakeState.Done);
                }
            }

            return Results.Ok(BotView.Of(bot));
        });
        routes.MapDelete("/api/bots/{id:guid}", (Guid id, IBotEraser eraser) =>
            eraser.Erase(id) ? Results.NoContent() : Results.NotFound());
    }
}
